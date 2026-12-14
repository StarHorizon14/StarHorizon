namespace Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;

/// <summary>
/// Физика реактора без зависимостей от ECS, чтобы её можно было проверить юнит-тестами.
/// Все ползунки и активность в диапазоне 0..1.
/// </summary>
public static class AnCoArdonReactorModel
{
    /// <summary>Доля мощности сверх текущего потребления, которую держит авторежим.</summary>
    public const float AutoHeadroom = 1.15f;

    /// <summary>Сколько авторежим добавляет к выработке, когда сеть забирает всё.</summary>
    public const float AutoSaturatedBoost = 1.25f;

    /// <summary>Сколько хладагента реально касается стержня.</summary>
    public static float Cooling(AnCoReactorRod rod, bool hasCoolant)
    {
        return hasCoolant ? Math.Clamp(rod.Coolant, 0f, 1f) * Math.Clamp(rod.Openness, 0f, 1f) : 0f;
    }

    /// <summary>Активность, к которой стремится стержень при текущих ползунках.</summary>
    public static float TargetActivity(AnCoReactorRod rod, AnCoReactorSettings s, bool hasCoolant)
    {
        return Math.Clamp(rod.Decay, 0f, 1f) * (1f - s.DampFactor * Cooling(rod, hasCoolant));
    }

    /// <summary>
    /// Разжигает стержни после того, как реактор набрал энергию розжига.
    /// Возвращает количество стержней, в которых пошёл распад.
    /// </summary>
    public static int Ignite(AnCoReactorRod[] rods, AnCoReactorSettings s, bool hasCoolant)
    {
        var count = 0;
        foreach (var rod in rods)
        {
            if (!rod.Present)
                continue;

            rod.Activity = TargetActivity(rod, s, hasCoolant);
            rod.Active = rod.Activity >= s.QuenchThreshold;
            if (rod.Active)
                count++;
            else
                rod.Activity = 0f;
        }

        return count;
    }

    /// <summary>
    /// Один шаг стержня: распад, затухание, нагрев и охлаждение.
    /// Возвращает израсходованный хладагент (ед).
    /// </summary>
    public static float StepRod(AnCoReactorRod rod, AnCoReactorSettings s, bool hasCoolant, float dt)
    {
        if (!rod.Present)
        {
            rod.Active = false;
            rod.Activity = 0f;
            rod.Temperature = s.AmbientTemperature;
            return 0f;
        }

        var k = Cooling(rod, hasCoolant);

        if (rod.Active)
        {
            var target = TargetActivity(rod, s, hasCoolant);
            rod.Activity += (target - rod.Activity) * MathF.Min(1f, s.ResponseRate * dt);

            // Хладагент задавил слабый распад - стержень затух.
            if (rod.Activity < s.QuenchThreshold)
            {
                rod.Active = false;
                rod.Activity = 0f;
            }
        }
        else
        {
            rod.Activity = 0f;
        }

        var heat = rod.Activity * s.HeatRate;
        var coolRate = s.PassiveCoolRate + k * s.CoolRate;
        rod.Temperature += (heat - coolRate * (rod.Temperature - s.AmbientTemperature)) * dt;
        rod.Temperature = MathF.Max(rod.Temperature, s.AmbientTemperature);

        return rod.Active ? k * s.CoolantPerSecond * dt : 0f;
    }

    public static int ActiveCount(AnCoReactorRod[] rods)
    {
        var count = 0;
        foreach (var rod in rods)
        {
            if (rod.Present && rod.Active)
                count++;
        }

        return count;
    }

    public static int PresentCount(AnCoReactorRod[] rods)
    {
        var count = 0;
        foreach (var rod in rods)
        {
            if (rod.Present)
                count++;
        }

        return count;
    }

    /// <summary>Температура реактора - самый горячий стержень.</summary>
    public static float Temperature(AnCoReactorRod[] rods, AnCoReactorSettings s)
    {
        var max = s.AmbientTemperature;
        foreach (var rod in rods)
        {
            if (rod.Present)
                max = MathF.Max(max, rod.Temperature);
        }

        return max;
    }

    /// <summary>Выработка всех активных стержней, Вт.</summary>
    public static float Output(AnCoReactorRod[] rods, AnCoReactorSettings s)
    {
        var sum = 0f;
        foreach (var rod in rods)
        {
            if (rod.Present && rod.Active)
                sum += rod.Activity * s.PowerPerRod;
        }

        return sum;
    }

    /// <summary>Аварийное отключение: распад вниз, хладагент и открытость на максимум.</summary>
    public static void EmergencyShutdown(AnCoReactorRod[] rods)
    {
        foreach (var rod in rods)
        {
            rod.Decay = 0f;
            rod.Coolant = 1f;
            rod.Openness = 1f;
        }
    }

    /// <summary>
    /// Желаемая выработка для авторежима по тому, сколько сеть реально забирает.
    /// Если сеть забирает всё, что даём, - поднимаем выработку, иначе держим небольшой запас.
    /// </summary>
    public static float AutoDesiredPower(float currentSupply, float maxSupply)
    {
        if (maxSupply <= 0f || currentSupply >= maxSupply * 0.95f)
            return maxSupply * AutoSaturatedBoost + 10_000f;

        return currentSupply * AutoHeadroom + 5_000f;
    }

    /// <summary>
    /// Авторежим: подбирает ползунки активных стержней так, чтобы выработать <paramref name="desiredPower"/>
    /// и удержать температуру ниже безопасной. Без хладагента безопасный распад слишком мал - реактор затухает.
    /// </summary>
    public static void Auto(AnCoReactorRod[] rods, AnCoReactorSettings s, bool hasCoolant, float desiredPower)
    {
        var active = ActiveCount(rods);
        if (active == 0)
            return;

        var safeTemperature = s.WarningTemperature * s.AutoSafeFraction;
        var safeDelta = MathF.Max(1f, safeTemperature - s.AmbientTemperature);
        var minActivity = s.QuenchThreshold * 2f;

        var activity = Math.Clamp(desiredPower / (active * s.PowerPerRod), minActivity, 1f);

        foreach (var rod in rods)
        {
            if (!rod.Present || !rod.Active)
                continue;

            rod.Openness = 1f;

            float k;
            var a = activity;
            if (hasCoolant)
            {
                // Равновесие: a * HeatRate = (Passive + k * CoolRate) * dT
                a = MathF.Min(a, (s.PassiveCoolRate + s.CoolRate) * safeDelta / s.HeatRate);
                var needed = a * s.HeatRate / safeDelta;
                k = Math.Clamp((needed - s.PassiveCoolRate) / s.CoolRate, 0.1f, 1f);
            }
            else
            {
                a = MathF.Min(a, s.PassiveCoolRate * safeDelta / s.HeatRate);
                k = 0f;
            }

            rod.Coolant = hasCoolant ? k : 1f;

            var decay = a / MathF.Max(0.01f, 1f - s.DampFactor * k);

            // Стержень уже перегрет - сбрасываем распад, пока не остынет.
            if (rod.Temperature > safeTemperature)
                decay *= 0.5f;

            rod.Decay = Math.Clamp(decay, 0f, 1f);
        }
    }
}
