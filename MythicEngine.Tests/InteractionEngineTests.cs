using System.Collections.Generic;
using MythicEngine;
using Xunit;

namespace MythicEngine.Tests
{
    public class InteractionEngineTests
    {
        [Fact]
        public void Fire_vs_Earth_Clear_Returns_1_5()
        {
            var engine = new MythicInteractionEngine();

            var result = engine.CalculateInteraction(
                new List<Trait> { Trait.Fire },
                new List<Trait> { Trait.Earth },
                EnvironmentType.Clear);

            Assert.Equal(1.5, result);
        }

        [Fact]
        public void Fire_vs_Water_Clear_Returns_1_0()
        {
            var engine = new MythicInteractionEngine();

            var result = engine.CalculateInteraction(
                new List<Trait> { Trait.Fire },
                new List<Trait> { Trait.Water },
                EnvironmentType.Clear);

            Assert.Equal(1.0, result);
        }

        [Fact]
        public void Fire_vs_Earth_Rain_Returns_1_25()
        {
            var engine = new MythicInteractionEngine();

            var result = engine.CalculateInteraction(
                new List<Trait> { Trait.Fire },
                new List<Trait> { Trait.Earth },
                EnvironmentType.Rain);

            Assert.Equal(1.25, result);
        }
    }
}