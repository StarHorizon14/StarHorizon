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
                CoolantLevel = coolant,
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

        [TestCase(1f, 0f, 1f, 1f)]
        [TestCase(1f, 1f, 1f, 0f)]
        [TestCase(0f, 1f, 1f, -1f)]
        [TestCase(0.3f, 0.6f, 1f, -0.3f)]
        [TestCase(1f, 0.5f, 0.5f, 0.75f)]
        public void HeatBalanceMatchesFormula(float a, float c, float o, float expected)
        {
            var rod = Rod(c, a, o);
            Assert.That(AnCoArdonReactorModel.HeatBalance(rod, true), Is.EqualTo(expected).Within(1e-5f));
        }

        [Test]
        public void TableExampleGives75Percent()
        {
            // a = 100%, o = 50%, c = 50% -> t = 75.
            var rod = Rod(0.5f, 1f, 0.5f);
            Assert.That(AnCoArdonReactorModel.HeatBalance(rod, true) * 100f, Is.EqualTo(75f).Within(1e-4f));
        }

        [Test]
        public void ActivityMatchingCoolingIsEquilibrium()
        {
            // a = c * o -> t = 0 (диагональ таблицы).
            for (var i = 0; i <= 10; i++)
            {
                var rod = Rod(i / 10f, i / 10f, 1f);
                Assert.That(AnCoArdonReactorModel.HeatBalance(rod, true), Is.EqualTo(0f).Within(1e-5f));
            }
        }

        [Test]
        public void CoolantLevelCatchesUpTenPercentPerSecond()
        {
            var s = new AnCoReactorSettings();
            var rod = Rod(0f, 0.5f, 1f);
            rod.Active = true;
            rod.Coolant = 1f;

            Run(new[] { rod }, s, true, 5f);
            Assert.That(rod.CoolantLevel, Is.EqualTo(0.5f).Within(0.01f));

            Run(new[] { rod }, s, true, 10f);
            Assert.That(rod.CoolantLevel, Is.EqualTo(1f).Within(1e-4f));
        }

        [Test]
        public void OpennessActsInstantly()
        {
            var s = new AnCoReactorSettings();
            var rod = Rod(1f, 1f, 1f);
            Assert.That(AnCoArdonReactorModel.Cooling(rod, true), Is.EqualTo(1f));
            rod.Openness = 0f;
            Assert.That(AnCoArdonReactorModel.Cooling(rod, true), Is.EqualTo(0f));
        }

        [Test]
        public void WeakActivityDoesNotIgnite()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 0.5f, 1f));

            Assert.That(AnCoArdonReactorModel.Ignite(rods, s, true), Is.EqualTo(0));
        }

        [Test]
        public void ReducingActivityQuenchesRunningRod()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(0.2f, 0.6f, 1f));
            Assert.That(AnCoArdonReactorModel.Ignite(rods, s, true), Is.EqualTo(1));
            Run(rods, s, true, 30f);

            rods[0].Decay = 0f;
            rods[0].Coolant = 1f;
            Run(rods, s, true, 300f);

            Assert.That(AnCoArdonReactorModel.ActiveCount(rods), Is.EqualTo(0));
        }

        [Test]
        public void OutputGrowsWithRodHeat()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(0f, 0.4f, 1f));
            AnCoArdonReactorModel.Ignite(rods, s, true);

            Run(rods, s, true, 20f);
            var early = AnCoArdonReactorModel.Output(rods, s);
            Run(rods, s, true, 20f);
            var later = AnCoArdonReactorModel.Output(rods, s);

            Assert.That(early, Is.GreaterThan(0f));
            Assert.That(later, Is.GreaterThan(early));
        }

        [Test]
        public void BalancedRodHoldsTemperature()
        {
            var s = new AnCoReactorSettings { PassiveCoolRate = 0f };
            var rods = Rods(Rod(0.5f, 0.5f, 1f));
            rods[0].Active = true;
            rods[0].Temperature = 600f;

            Run(rods, s, true, 120f);

            Assert.That(rods[0].Temperature, Is.EqualTo(600f).Within(0.01f));
        }

        [Test]
        public void NoCoolantOverheatsPastCritical()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 0.8f, 1f));
            AnCoArdonReactorModel.Ignite(rods, s, false);

            Run(rods, s, false, 300f);

            Assert.That(AnCoArdonReactorModel.Temperature(rods, s), Is.GreaterThan(s.CriticalTemperature));
        }

        [Test]
        public void EmergencyShutdownQuenchesEverything()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(0.2f, 1f, 0.2f), Rod(0.5f, 0.9f, 0.5f));
            AnCoArdonReactorModel.Ignite(rods, s, true);
            Run(rods, s, true, 30f);

            AnCoArdonReactorModel.EmergencyShutdown(rods);
            Run(rods, s, true, 600f);

            Assert.That(AnCoArdonReactorModel.ActiveCount(rods), Is.EqualTo(0));
            Assert.That(AnCoArdonReactorModel.Output(rods, s), Is.EqualTo(0f));
        }

        [Test]
        public void AutoModeFollowsDemandAndStaysSafe()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(0.2f, 0.6f, 1f), Rod(0.2f, 0.6f, 1f), Rod(0.2f, 0.6f, 1f), Rod(0.2f, 0.6f, 1f));
            AnCoArdonReactorModel.Ignite(rods, s, true);

            const float demand = 120_000f;
            for (var t = 0f; t < 900f; t += Dt)
            {
                var max = AnCoArdonReactorModel.Output(rods, s);
                var current = MathF.Min(max, demand);
                AnCoArdonReactorModel.Auto(rods, s, true, AnCoArdonReactorModel.AutoDesiredPower(current, max));
                foreach (var rod in rods)
                    AnCoArdonReactorModel.StepRod(rod, s, true, Dt);
            }

            var output = AnCoArdonReactorModel.Output(rods, s);
            Assert.That(output, Is.GreaterThanOrEqualTo(demand));
            Assert.That(AnCoArdonReactorModel.Temperature(rods, s), Is.LessThan(s.WarningTemperature));
        }

        [Test]
        public void AutoModeWithoutCoolantDoesNotExplode()
        {
            var s = new AnCoReactorSettings();
            var rods = Rods(Rod(1f, 0.8f, 1f), Rod(1f, 0.8f, 1f));
            AnCoArdonReactorModel.Ignite(rods, s, false);

            for (var t = 0f; t < 900f; t += Dt)
            {
                var max = AnCoArdonReactorModel.Output(rods, s);
                AnCoArdonReactorModel.Auto(rods, s, false, AnCoArdonReactorModel.AutoDesiredPower(max, max));
                foreach (var rod in rods)
                    AnCoArdonReactorModel.StepRod(rod, s, false, Dt);
            }

            Assert.That(AnCoArdonReactorModel.Temperature(rods, s), Is.LessThan(s.CriticalTemperature));
        }
    }
}
