using Abilities.SecondEdition;
using Content;
using Upgrade;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class HypeFazon : ResistanceRacerGreen
    {
        public HypeFazon() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Hype Fazon",
                pilotTitle: "Green Ace",
                faction: Faction.Resistance,
                initiative: 6,
                cost: 12,
                loadoutValue: 24,
                isLimited: true,
                charges: 1,
                regensCharges: 1,
                abilityType: typeof(HypeFazonAbility),
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Missile,
                    UpgradeType.Astromech,
                    UpgradeType.Tech,
                    UpgradeType.Modification
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "hypefazon-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HypeFazonAbility : GenericAbility
    {
        // After you perform a [boost] or [roll] action, you must spend 1[charge], if able.
        // During the Engagement Phase, if your[charge] is active, treat your initiative value as 3."

        public override void ActivateAbility()
        {

        }

        public override void DeactivateAbility()
        {

        }
    }
}