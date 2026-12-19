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

    /// <summary>Коэффициент регулятора авторежима: тепловыделение на единицу ошибки нагрева.</summary>
    public const float AutoGain = 4f;

    /// <summary>Сколько хладагента реально касается стержня: c * o (текущий уровень, не уставка).</summary>
    public static float Cooling(AnCoReactorRod rod, bool hasCoolant)
    {
        return hasCoolant ? Math.Clamp(rod.CoolantLevel, 0f, 1f) * Math.Clamp(rod.Openness, 0f, 1f) : 0f;
    }

    /// <summary>
    /// Тепловыделение стержня по формуле t = a - c * o, в диапазоне -1..1 (в процентах: t = (a - c*o) * 100).
    /// Положительное - стержень греется, отрицательное - остывает, ноль - температура держится.
    /// </summary>
    public static float HeatBalance(AnCoReactorRod rod, bool hasCoolant)
    {
        return Math.Clamp(rod.Decay, 0f, 1f) - Cooling(rod, hasCoolant);
    }

    /// <summary>Нормированный нагрев стержня 0..1: 0 - комнатная, 1 - порог предупреждения.</summary>
    public static float HeatFraction(AnCoReactorRod rod, AnCoReactorSettings s)
    {
        var range = MathF.Max(1f, s.WarningTemperature - s.AmbientTemperature);
        return Math.Clamp((rod.Temperature - s.AmbientTemperature) / range, 0f, 1f);
    }

    /// <summary>
    /// Разжигает стержни после того, как реактор набрал энергию розжига.
    /// Стержень разгорается, только если t = a - c*o положительно. Возвращает число разгоревшихся стержней.
    /// </summary>
    public static int Ignite(AnCoReactorRod[] rods, AnCoReactorSettings s, bool hasCoolant)
    {
        var count = 0;
        foreach (var rod in rods)
        {
            if (!rod.Present)
                continue;

            rod.Active = HeatBalance(rod, hasCoolant) >= s.QuenchThreshold;
            rod.Activity = HeatFraction(rod, s);
            if (rod.Active)
                count++;
        }

        return count;
    }

    /// <summary>
    /// Один шаг стержня. Открытость действует сразу, фактический уровень хладагента
    /// догоняет уставку на <see cref="AnCoReactorSettings.CoolantChangeRate"/> в секунду.
    /// Температура стержня меняется на t * HeatRate в секунду, выработка зависит от температуры.
    /// Возвращает израсходованный хладагент (ед).
    /// </summary>
    public static float StepRod(AnCoReactorRod rod, AnCoReactorSettings s, bool hasCoolant, float dt)
    {
        if (!rod.Present)
        {
            rod.Active = false;
            rod.Activity = 0f;
            rod.CoolantLevel = rod.Coolant;
            rod.Temperature = s.AmbientTemperature;
            return 0f;
        }

        // Хладагент: уровень тянется к уставке с постоянной скоростью.
        var maxStep = s.CoolantChangeRate * dt;
        rod.CoolantLevel += Math.Clamp(rod.Coolant - rod.CoolantLevel, -maxStep, maxStep);
        rod.CoolantLevel = Math.Clamp(rod.CoolantLevel, 0f, 1f);

        var k = Cooling(rod, hasCoolant);

        if (rod.Active)
        {
            var t = HeatBalance(rod, hasCoolant);
            rod.Temperature += t * s.HeatRate * dt;
            rod.Temperature -= s.PassiveCoolRate * (rod.Temperature - s.AmbientTemperature) * dt;
            rod.Temperature = MathF.Max(rod.Temperature, s.AmbientTemperature);
            rod.Activity = HeatFraction(rod, s);

            // Остыл до комнатной и ничто не греет - стержень затух.
            if (rod.Activity < s.QuenchThreshold && t <= 0f)
            {
                rod.Active = false;
                rod.Activity = 0f;
            }
        }
        else
        {
            // Неактивный стержень остывает сам и хладагентом.
            var coolRate = s.PassiveCoolRate + k * s.CoolRate;
            rod.Temperature -= coolRate * (rod.Temperature - s.AmbientTemperature) * dt;
            rod.Temperature = MathF.Max(rod.Temperature, s.AmbientTemperature);
            rod.Activity = 0f;
        }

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
    /// Авторежим: ведёт температуру каждого активного стержня к значению, дающему <paramref name="desiredPower"/>,
    /// не выше безопасной. Целевое тепловыделение t считается пропорционально ошибке температуры;
    /// t &gt; 0 набирается активностью (хладагент 0), t &lt; 0 - хладагентом (активность 0), открытость 1.
    /// Без хладагента остывание только пассивное, поэтому реактор просто держит безопасную температуру.
    /// </summary>
    public static void Auto(AnCoReactorRod[] rods, AnCoReactorSettings s, bool hasCoolant, float desiredPower)
    {
        var active = ActiveCount(rods);
        if (active == 0)
            return;

        var safeFraction = Math.Clamp(s.AutoSafeFraction, 0f, 1f);
        var minFraction = s.QuenchThreshold * 2f;
        var fraction = Math.Clamp(desiredPower / (active * s.PowerPerRod), minFraction, safeFraction);

        foreach (var rod in rods)
        {
            if (!rod.Present || !rod.Active)
                continue;

            rod.Openness = 1f;

            var error = fraction - HeatFraction(rod, s);
            var t = Math.Clamp(error * AutoGain, -1f, 1f);

            if (t >= 0f || !hasCoolant)
            {
                rod.Decay = MathF.Max(t, 0f);
                rod.Coolant = 0f;
            }
            else
            {
                rod.Decay = 0f;
                rod.Coolant = -t;
            }
        }
    }
}
