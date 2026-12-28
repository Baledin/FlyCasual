using BoardTools;
using System.Collections.Generic;
using UnityEngine;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class MandalorianTactics : GenericUpgrade
    {
        public MandalorianTactics() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Mandalorian Tactics",
                UpgradeType.Talent,
                cost: 0,
                restriction: new FactionRestriction(Faction.Scum),
                abilityType: typeof(Abilities.SecondEdition.MandalorianTacticsAbility)
            );
            IsHidden = true;
        }
    }
}

namespace Abilities.SecondEdition
{
    // While defending, if there is at least one enemy ship at range 0, you may reroll one of your blank results.
    public class MandalorianTacticsAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            AddDiceModification(
                HostName,
                IsDiceModificationAvailable,
                GetDiceModificationAiPriority,
                DiceModificationType.Reroll,
                1,
                new List<DieSide> { DieSide.Blank }
            );
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }

        private bool IsDiceModificationAvailable()
        {
            if (Combat.AttackStep != CombatStep.Defence) return false;

            if (Combat.Defender == null || Combat.Defender.ShipId != HostShip.ShipId) return false;

            return Board.GetShipsAtRange(HostShip, new Vector2(0, 0), Team.Type.Enemy).Count > 0;
        }

        private int GetDiceModificationAiPriority()
        {
            return Combat.DiceRollDefence.BlanksNotRerolled > 0 ? 95 : 0;
        }
    }
}