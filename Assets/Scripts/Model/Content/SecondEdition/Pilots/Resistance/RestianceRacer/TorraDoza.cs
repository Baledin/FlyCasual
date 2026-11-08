using Abilities.SecondEdition;
using Content;
using Upgrade;

namespace Ship.SecondEdition.ResistanceRacerBlue
{
    public class TorraDoza : ResistanceRacerBlue
    {
        public TorraDoza() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Torra Doza",
                pilotTitle: "Blue Ace",
                faction: Faction.Resistance,
                initiative: 5,
                cost: 10,
                loadoutValue: 6,
                isLimited: true,
                abilityType: typeof(TorraDozaAbility),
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

            PilotNameCanonical = "torradoza-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class TorraDozaAbility : GenericAbility
    {
        // While you defend or perform a primary attack, if the speed of your revealed maneuver is 3-4, you may roll 1 additional die.

        public override void ActivateAbility()
        {
            HostShip.AfterGotNumberOfPrimaryWeaponAttackDice += CheckAdditionalDie;
            HostShip.AfterGotNumberOfDefenceDice += CheckAdditionalDie;
        }

        public override void DeactivateAbility()
        {
            HostShip.AfterGotNumberOfPrimaryWeaponAttackDice -= CheckAdditionalDie;
            HostShip.AfterGotNumberOfDefenceDice -= CheckAdditionalDie;
        }

        private void CheckAdditionalDie(ref int count)
        {
            if (HostShip.RevealedManeuver.Speed is >= 3 and <= 4)
            {
                Messages.ShowInfoToHuman($"{HostShip.PilotInfo.PilotName}: Adds 1 die if revealed maneuver is speed 3 or 4.");
                count++;
            }
        }
    }
}