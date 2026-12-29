using Content;
using System.Collections.Generic;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class FennecShandGunner : GenericUpgrade
    {
        public FennecShandGunner()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Fennec Shand",
                type: UpgradeType.Gunner,
                cost: 0,
                abilityType: typeof(Abilities.SecondEdition.FennecShandGunnerAbility),
                isLimited: true,
                legalityInfo: new List<Legality> { Legality.XWA });
            IsHidden = true;
            ImageUrl = "Pilots/bobafett-armedanddangerous";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class FennecShandGunnerAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnAttackStartAsAttacker += RegisterFennecShandGunnerAttackAbility;
            HostShip.OnAttackStartAsDefender += RegisterFennecShandGunnerDefenceAbility;
            //TODO does this need corresponding OnAttackEnd handlers to restore agility? 
        }

        private void RegisterFennecShandGunnerDefenceAbility()
        {
            // When defending, the enemy is the attacker, not Selection.AnotherShip (which is the defender)
            if (ActionsHolder.HasTargetLockOn(HostShip, Combat.Attacker))
            {
                Combat.Attacker.AfterGotNumberOfAttackDice += ReduceAttackDice;
            }
        }

        private void ReduceAttackDice(ref int count)
        {
            Combat.Attacker.AfterGotNumberOfAttackDice -= ReduceAttackDice;

            Messages.ShowInfo($"Fennec Shand: {Combat.Attacker.PilotInfo.PilotName} loses 1 attack die");

            count--;
        }

        private void RegisterFennecShandGunnerAttackAbility()
        {
            if (ActionsHolder.HasTargetLockOn(HostShip, Selection.AnotherShip) && Combat.ShotInfo.Range > 0)
            {
                Combat.Defender.AfterGotNumberOfDefenceDice += ReduceDefenseDice;
            }
        }

        protected void ReduceDefenseDice(ref int count)
        {
            Combat.Defender.AfterGotNumberOfDefenceDice -= ReduceDefenseDice;

            Messages.ShowInfo($"Fennec Shand: {Selection.AnotherShip.PilotInfo.PilotName} loses 1 agility");

            count--;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnAttackStartAsAttacker -= RegisterFennecShandGunnerAttackAbility;
            HostShip.OnAttackStartAsDefender -= RegisterFennecShandGunnerDefenceAbility;
        }
    }
}