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
        // Ships whose dice count is currently subscribed to by this ability, so the subscription can be cleared
        private GenericShip _pendingAttackerDiceShip;
        private GenericShip _pendingDefenderDiceShip;

        public override void ActivateAbility()
        {
            HostShip.OnAttackStartAsAttacker += RegisterFennecShandGunnerAttackAbility;
            HostShip.OnAttackStartAsDefender += RegisterFennecShandGunnerDefenceAbility;
            GenericShip.OnAttackFinishGlobal += ClearPendingReductions;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnAttackStartAsAttacker -= RegisterFennecShandGunnerAttackAbility;
            HostShip.OnAttackStartAsDefender -= RegisterFennecShandGunnerDefenceAbility;
            GenericShip.OnAttackFinishGlobal -= ClearPendingReductions;

            ClearPendingReductions(null);
        }

        private void RegisterFennecShandGunnerDefenceAbility()
        {
            ClearPendingAttackerReduction();

            // When defending, the enemy is the attacker, not Selection.AnotherShip (which is the defender)
            if (ActionsHolder.HasTargetLockOn(HostShip, Combat.Attacker))
            {
                _pendingAttackerDiceShip = Combat.Attacker;
                Combat.Attacker.AfterGotNumberOfAttackDice += ReduceAttackDice;
            }
        }

        private void ReduceAttackDice(ref int count)
        {
            ClearPendingAttackerReduction();

            // Check the lock at the point of reducing, so the ability only applies while the lock is held
            if (!ActionsHolder.HasTargetLockOn(HostShip, Combat.Attacker)) return;

            Messages.ShowInfo($"Fennec Shand: {Combat.Attacker.PilotInfo.PilotName} loses 1 attack die");

            count--;
        }

        private void RegisterFennecShandGunnerAttackAbility()
        {
            ClearPendingDefenderReduction();

            if (ActionsHolder.HasTargetLockOn(HostShip, Combat.Defender) && Combat.ShotInfo.Range > 0)
            {
                _pendingDefenderDiceShip = Combat.Defender;
                Combat.Defender.AfterGotNumberOfDefenceDice += ReduceDefenseDice;
            }
        }

        private void ReduceDefenseDice(ref int count)
        {
            ClearPendingDefenderReduction();

            // Check the lock at the point of reducing, so the ability only applies while the lock is held
            if (!ActionsHolder.HasTargetLockOn(HostShip, Combat.Defender)) return;

            Messages.ShowInfo($"Fennec Shand: {Combat.Defender.PilotInfo.PilotName} loses 1 agility");

            count--;
        }

        // Called at the end of every attack, and when the ability is deactivated, so nothing is left subscribed
        private void ClearPendingReductions(GenericShip ship)
        {
            ClearPendingAttackerReduction();
            ClearPendingDefenderReduction();
        }

        private void ClearPendingAttackerReduction()
        {
            if (_pendingAttackerDiceShip != null)
            {
                _pendingAttackerDiceShip.AfterGotNumberOfAttackDice -= ReduceAttackDice;
                _pendingAttackerDiceShip = null;
            }
        }

        private void ClearPendingDefenderReduction()
        {
            if (_pendingDefenderDiceShip != null)
            {
                _pendingDefenderDiceShip.AfterGotNumberOfDefenceDice -= ReduceDefenseDice;
                _pendingDefenderDiceShip = null;
            }
        }
    }
}
