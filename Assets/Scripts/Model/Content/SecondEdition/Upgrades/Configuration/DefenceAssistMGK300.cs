using Actions;
using ActionsList;
using Arcs;
using Content;
using Ship.SecondEdition.TIERbHeavy;
using Ship.SecondEdition.TIERbHeavyFO;
using System.Collections.Generic;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class DefenceAssistMGK300 : GenericUpgrade
    {
        public DefenceAssistMGK300() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Defence-Assist MGK-300",
                UpgradeType.Configuration,
                cost: 0,
                addActions: new List<ActionInfo>()
                {
                    new(typeof(CalculateAction)),
                    new(typeof(ReinforceAction))
                },
                addActionLink: new LinkedActionInfo(typeof(ReinforceAction), typeof(CalculateAction), ActionColor.White),
                restriction: new ShipRestriction(typeof(TIERbHeavy),
                    typeof(TIERbHeavyFO)),
                abilityType: typeof(Abilities.SecondEdition.DefenceAssistMGK300Ability),
                legalityInfo: new List<Legality> { Legality.XWA }
            );
        }
    }
}

namespace Abilities.SecondEdition
{
    public class DefenceAssistMGK300Ability : GenericAbility
    {
        public override void ActivateAbility()
        {
            AddDiceModification(
                "Defence-Assist MGK-300",
                CheckConditions,
                () => 100,
                DiceModificationType.Change,
                1,
                new List<DieSide> { DieSide.Crit },
                sideCanBeChangedTo: DieSide.Success,
                timing: DiceModificationTimingType.CompareResults);
        }
        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }

        private bool CheckConditions()
        {
            if (Combat.Defender == HostShip && HostShip.IsReinforced)
            {
                if (HostShip.Tokens.HasToken(typeof(Tokens.ReinforceForeToken)))
                {
                    return HostShip.SectorsInfo.IsShipInSector(Combat.Attacker, ArcType.FullFront);
                }

                return HostShip.SectorsInfo.IsShipInSector(Combat.Attacker, ArcType.FullRear);
            }
            return false;
        }
    }
}