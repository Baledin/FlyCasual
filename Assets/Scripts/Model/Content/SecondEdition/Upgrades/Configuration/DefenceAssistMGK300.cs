using Actions;
using ActionsList;
using Arcs;
using Content;
using Ship;
using Ship.SecondEdition.TIERbHeavy;
using Ship.SecondEdition.TIERbHeavyFO;
using System.Collections.Generic;
using System.Linq;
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
            HostShip.OnGenerateDiceModificationsCompareResults += AddDefenceAssistDiceModification;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnGenerateDiceModificationsCompareResults -= AddDefenceAssistDiceModification;
        }

        private void AddDefenceAssistDiceModification(GenericShip ship)
        {
            GenericAction action = new GenericAction
            {
                Name = "Defence-Assist MGK-300",
                DiceModificationName = "Defence-Assist MGK-300",
                ImageUrl = HostUpgrade.ImageUrl,
                HostShip = HostShip,
                Source = HostUpgrade,
                DiceModificationTiming = DiceModificationTimingType.CompareResults,
                CheckDiceModificationAvailable = CheckConditions,
                GenerateDiceModificationAiPriority = () => 100,
                DoDiceModification = callback =>
                {
                    Combat.DiceRollAttack.ChangeOne(DieSide.Crit, DieSide.Success);
                    Combat.DiceRollDefence.UpdateDiceCompareHelperPrediction();
                    callback();
                }
            };
            ship.AddAvailableDiceModificationOwn(action);
        }

        private bool CheckConditions()
        {
            if (Combat.Defender == HostShip && HostShip.IsReinforced
                && Combat.DiceRollAttack.DiceList.Any(die => die.Side == DieSide.Crit && !die.CannotBeModified))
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