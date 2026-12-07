using Content;
using Ship.SecondEdition.FiresprayClassPatrolCraft;
using System.Collections.Generic;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class SlaveISep : GenericUpgrade
    {
        public SlaveISep() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Slave I",
                UpgradeType.Title,
                cost: 0,
                isLimited: true,
                addSlot: new UpgradeSlot(UpgradeType.Gunner),
                restrictions: new UpgradeCardRestrictions(
                    new ShipRestriction(typeof(Ship.SecondEdition.FiresprayClassPatrolCraft.FiresprayClassPatrolCraft)),
                    new FactionRestriction(Faction.Scum, Faction.Separatists)
                ),
                abilityType: typeof(Abilities.SecondEdition.SlaveISeparatistsAbility),
                legalityInfo: new List<Legality> { Legality.StandardLegal, Legality.ExtendedLegal }
            );

            NameCanonical = "slavei-swz82";
        }
    }

    public class SlaveISepXWA : SlaveISep
    {
        public SlaveISepXWA() : base()
        {
            UpgradeInfo.Cost = 0;
            UpgradeInfo.LegalityInfo = new List<Legality> { Legality.XWA };
            UpgradeInfo.Restrictions.AddRestriction(new PilotRestriction(typeof(AurraSingXWA), typeof(BobaFettSepXWA),
                typeof(HondoOhnakaXWA), typeof(JangoFettXWA), typeof(ZamWesellXWA), typeof(BobaFettXWA)));
        }
    }
}

namespace Abilities.SecondEdition
{
    public class SlaveISeparatistsAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            AddDiceModification(
                "Slave I",
                IsAvailable,
                GetAiPriority,
                DiceModificationType.Change,
                count: 1,
                sidesCanBeSelected: new List<DieSide>() { DieSide.Success },
                sideCanBeChangedTo: DieSide.Crit
            );
        }

        private bool IsAvailable()
        {
            return Combat.ArcForShot.ArcType == Arcs.ArcType.Front
                && Combat.Defender.SectorsInfo.IsShipInSector(HostShip, Arcs.ArcType.FullRear)
                && Combat.DiceRollAttack.HasResult(DieSide.Success);
        }

        private int GetAiPriority()
        {
            return 20;
        }

        public override void DeactivateAbility()
        {
            RemoveDiceModification();
        }
    }
}