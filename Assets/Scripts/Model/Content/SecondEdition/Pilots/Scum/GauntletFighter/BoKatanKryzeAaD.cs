using Abilities.SecondEdition;
using Content;
using System.Collections.Generic;
using Upgrade;
using UpgradesList.SecondEdition;

namespace Ship.SecondEdition.GauntletFighter
{
    public class BoKatanKryzeAaD : GauntletFighter
    {
        public BoKatanKryzeAaD() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Bo-Katan Kryze",
                pilotTitle: "Armed and Dangerous",
                faction: Faction.Scum,
                initiative: 4,
                loadoutValue: 0,
                cost: 16,
                charges: 2,
                isLimited: true,
                legality: new List<Legality> { Legality.XWA },
                isStandardLayout: true,
                abilityType: typeof(BoKatanKryzeScumAbility),
                extraUpgradeIcons: new List<UpgradeType>
                {
                    UpgradeType.Configuration,
                    UpgradeType.Talent,
                    UpgradeType.Crew,
                    UpgradeType.Gunner
                }
            );
            DefaultUpgrades.Remove(typeof(SwivelWingDown));
            MustHaveUpgrades.Add(typeof(WingedReversal));

            PilotNameCanonical = "bokatankryze-armedanddangerous";

            MustHaveUpgrades.Add(typeof(MandalorianTactics));
            MustHaveUpgrades.Add(typeof(NiteOwlSentries));
            MustHaveUpgrades.Add(typeof(VeteranTailGunner));

        }
    }
}

namespace Abilities.SecondEdition
{
    // When you perform an attack, if you are at range 0-1 of the defender, you may reroll one die.
    public class BoKatanKryzeScumAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            AddDiceModification(
                HostName,
                IsAvailable,
                AiPriority,
                DiceModificationType.Reroll,
                1
            );
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }

        private bool IsAvailable()
        {
            if (Combat.AttackStep != CombatStep.Attack) return false;

            if (Combat.Attacker == null || Combat.Attacker.ShipId != HostShip.ShipId) return false;

            if (Combat.Defender == null) return false;

            BoardTools.DistanceInfo distanceInfo = new BoardTools.DistanceInfo(HostShip, Combat.Defender);
            if (distanceInfo.Range > 1) return false;

            return true;
        }

        private int AiPriority()
        {
            int result = 0;

            if (Combat.AttackStep == CombatStep.Attack)
            {
                int focuses = Combat.DiceRollAttack.FocusesNotRerolled;
                int blanks = Combat.DiceRollAttack.BlanksNotRerolled;

                if (blanks + focuses > 0) result = 90;
            }

            return result;
        }
    }
}