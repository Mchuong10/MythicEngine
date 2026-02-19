using System;
using System.Collections.Generic;

namespace MythicEngine
{
    public enum Trait
    {
        Fire,
        Water,
        Earth,
        Air,
        Metal,
        Shadow,
        Light
    }

    public enum EnvironmentType
    {
        Clear,
        Rain,
        Drought,
        Storm,
        Eclipse
    }

    public class MythicInteractionEngine
    {
        public double CalculateInteraction(
            List<Trait> attackerTraits,
            List<Trait> defenderTraits,
            EnvironmentType environment)
        {
            double multiplier = 1.0;

            foreach (var attackTrait in attackerTraits)
            {
                foreach (var defendTrait in defenderTraits)
                {
                    multiplier *= GetBaseMultiplier(attackTrait, defendTrait);
                }
            }

            multiplier = ApplyEnvironmentModifiers(multiplier,
                                                   attackerTraits,
                                                   environment);

            return Math.Round(multiplier, 2);
        }

        private double GetBaseMultiplier(Trait attacker, Trait defender)
        {
            if (attacker == Trait.Fire && defender == Trait.Earth)
                return 1.5;

            if (attacker == Trait.Water && defender == Trait.Fire)
                return 1.5;

            if (attacker == Trait.Earth && defender == Trait.Air)
                return 1.5;

            if (attacker == Trait.Air && defender == Trait.Water)
                return 1.5;

            if (attacker == Trait.Shadow && defender == Trait.Light)
                return 1.5;

            if (attacker == Trait.Light && defender == Trait.Shadow)
                return 1.5;

            return 1.0;
        }

        private double ApplyEnvironmentModifiers(
            double baseMultiplier,
            List<Trait> attackerTraits,
            EnvironmentType environment)
        {
            if (environment == EnvironmentType.Rain &&
                attackerTraits.Contains(Trait.Fire))
            {
                return baseMultiplier - 0.25;
            }

            if (environment == EnvironmentType.Drought &&
                attackerTraits.Contains(Trait.Fire))
            {
                return baseMultiplier + 0.25;
            }

            if (environment == EnvironmentType.Storm &&
                attackerTraits.Contains(Trait.Air))
            {
                return baseMultiplier + 0.25;
            }

            if (environment == EnvironmentType.Eclipse &&
                attackerTraits.Contains(Trait.Shadow))
            {
                return 2.0;
            }

            return baseMultiplier;
        }
    }
}