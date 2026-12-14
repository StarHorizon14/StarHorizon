using System;
using Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;
using NUnit.Framework;

namespace Content.Tests.Shared
{
    [TestFixture]
    public sealed class AnCoArdonReactorModelTest
    {
        private const float Dt = 0.5f;

        private static AnCoReactorRod Rod(float coolant, float decay, float openness)
        {
            return new AnCoReactorRod
            {
                Present = true,
                Coolant = coolant,
                Decay = decay,
                Openness = openness,
            };
        }

        private static AnCoReactorRod[] Rods(params AnCoReactorRod[] present)
        {
            var rods = new AnCoReactorRod[AnCoArdonReactorComponent.RodCount];
            for (var i = 0; i < rods.Length; i++)
                rods[i] = i < present.Length ? present[i] : new AnCoReactorRod();
            return rods;
        }

        private static float Run(AnCoReactorRod[] rods, AnCoReactorSettings s, bool hasCoolant, float seconds)
        {
            var used = 0f;
            for (var t = 0f; t < seconds; t += Dt)
            {
                foreach (var rod in rods)
                    used += AnCoArdonReactorModel.StepRod(rod, s, hasCoolant, Dt);
            }

            return used;
        }

        [Test]
        public void WeakDecayIsQuenchedByCoolant()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 0.08f, 1f));

            Assert.That(AnCoArdonReactorModel.Ignite(rods, s, true), Is.EqualTo(0));
        }

        [Test]
        public void ReducingDecayQuenchesRunningRod()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 0.6f, 1f));
            Assert.That(AnCoArdonReactorModel.Ignite(rods, s, true), Is.EqualTo(1));

            rods[0].Decay = 0.05f;
            Run(rods, s, true, 20f);

            Assert.That(AnCoArdonReactorModel.ActiveCount(rods), Is.EqualTo(0));
        }

        [Test]
        public void CooledRodStaysBelowWarning()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 1f, 1f), Rod(1f, 1f, 1f), Rod(1f, 1f, 1f), Rod(1f, 1f, 1f));
            AnCoArdonReactorModel.Ignite(rods, s, true);

            var used = Run(rods, s, true, 300f);

            Assert.That(AnCoArdonReactorModel.Temperature(rods, s), Is.LessThan(s.WarningTemperature));
            Assert.That(AnCoArdonReactorModel.Output(rods, s), Is.GreaterThan(0f));
            Assert.That(used, Is.GreaterThan(0f));
        }

        [Test]
        public void NoCoolantOverheatsPastCritical()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 0.8f, 1f));
            AnCoArdonReactorModel.Ignite(rods, s, true);

            Run(rods, s, false, 120f);

            Assert.That(AnCoArdonReactorModel.Temperature(rods, s), Is.GreaterThan(s.CriticalTemperature));
        }

        [Test]
        public void EmergencyShutdownQuenchesEverything()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(0.2f, 1f, 0.2f), Rod(0.5f, 0.9f, 0.5f));
            AnCoArdonReactorModel.Ignite(rods, s, true);

            AnCoArdonReactorModel.EmergencyShutdown(rods);
            Run(rods, s, true, 15f);

            Assert.That(AnCoArdonReactorModel.ActiveCount(rods), Is.EqualTo(0));
            Assert.That(AnCoArdonReactorModel.Output(rods, s), Is.EqualTo(0f));
        }

        [Test]
        public void AutoModeFollowsDemandAndStaysSafe()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 0.5f, 1f), Rod(1f, 0.5f, 1f), Rod(1f, 0.5f, 1f), Rod(1f, 0.5f, 1f));
            AnCoArdonReactorModel.Ignite(rods, s, true);

            const float demand = 120_000f;
            for (var t = 0f; t < 600f; t += Dt)
            {
                var max = AnCoArdonReactorModel.Output(rods, s);
                var current = MathF.Min(max, demand);
                AnCoArdonReactorModel.Auto(rods, s, true, AnCoArdonReactorModel.AutoDesiredPower(current, max));
                foreach (var rod in rods)
                    AnCoArdonReactorModel.StepRod(rod, s, true, Dt);
            }

            var output = AnCoArdonReactorModel.Output(rods, s);
            Assert.That(output, Is.GreaterThanOrEqualTo(demand));
            Assert.That(output, Is.LessThan(demand * 1.5f));
            Assert.That(AnCoArdonReactorModel.Temperature(rods, s), Is.LessThan(s.WarningTemperature));
        }

        [Test]
        public void AutoModeWithoutCoolantShutsDownInsteadOfExploding()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 0.8f, 1f), Rod(1f, 0.8f, 1f));
            AnCoArdonReactorModel.Ignite(rods, s, true);

            for (var t = 0f; t < 300f; t += Dt)
            {
                var max = AnCoArdonReactorModel.Output(rods, s);
                AnCoArdonReactorModel.Auto(rods, s, false, AnCoArdonReactorModel.AutoDesiredPower(max, max));
                foreach (var rod in rods)
                    AnCoArdonReactorModel.StepRod(rod, s, false, Dt);
            }

            Assert.That(AnCoArdonReactorModel.ActiveCount(rods), Is.EqualTo(0));
            Assert.That(AnCoArdonReactorModel.Temperature(rods, s), Is.LessThan(s.CriticalTemperature));
        }
    }
}
