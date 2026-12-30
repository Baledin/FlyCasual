using ActionsList;
using Arcs;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class HomingBeacon : GenericUpgrade
    {
        public HomingBeacon()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Homing Beacon",
                type: UpgradeType.Sensor,
                cost: 0,
                abilityType: typeof(Abilities.SecondEdition.HomingBeaconAbility),
                charges: 2,
                legalityInfo: new List<Legality> { Legality.XWA });
            IsHidden = true;
            ImageUrl = "Pilots/bobafett-armedanddangerous";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HomingBeaconAbility : GenericAbility
    {
        private bool _rangeRestrictionsIgnored;

        public override void ActivateAbility()
        {
            HostShip.BeforeActionIsPerformed += RegisterHomingBeaconAbilityOnAction;
            HostShip.OnMovementFinishSuccessfully += RegisterHomingBeaconAbilityOnMovement;
            HostShip.OnActionIsPerformed += ResetRangesAfterActionPerformed;
            HostShip.OnActionIsSkipped += ResetRangesAfterActionSkipped;
        }
        public override void DeactivateAbility()
        {
            HostShip.BeforeActionIsPerformed -= RegisterHomingBeaconAbilityOnAction;
            HostShip.OnMovementFinishSuccessfully -= RegisterHomingBeaconAbilityOnMovement;
            HostShip.OnActionIsPerformed -= ResetRangesAfterActionPerformed;
            HostShip.OnActionIsSkipped -= ResetRangesAfterActionSkipped;
        }

        private void RegisterHomingBeaconAbilityOnMovement(GenericShip ship)
        {
            if (HostUpgrade.State.Charges > 0)
            {
                if (HostShip.AssignedManeuver.IsAdvancedManeuver)
                {
                    RegisterAbilityTrigger(TriggerTypes.OnMovementFinish, delegate { UseHomingBeaconAcquireTargetLock(); });
                }
            }
        }

        private void RegisterHomingBeaconAbilityOnAction(GenericAction action, ref bool isFree)
        {
            if (HostUpgrade.State.Charges > 0 && action is TargetLockAction)
            {
                // Must resolve before the action's target selection, so the range change applies to it
                RegisterAbilityTrigger(TriggerTypes.BeforeActionIsPerformed, delegate { UseHomingBeaconTargetLock(); });
            }
        }

        private void UseHomingBeaconTargetLock()
        {
            AskToUseAbility(descriptionShort: "Homing Beacon",
                useByDefault: AlwaysUseByDefault,
                useAbility: UseHomingBeaconRanges,
                descriptionLong: "You may spend a charge to ignore range restrictions",
                imageHolder: HostShip,
                callback: Triggers.FinishTrigger);
        }

        private void UseHomingBeaconRanges(object sender, EventArgs e)
        {
            HostUpgrade.State.SpendCharge();

            _rangeRestrictionsIgnored = true;
            HostShip.SetTargetLockRange(0, int.MaxValue);

            DecisionSubPhase.ConfirmDecision();
        }

        private void ResetRangesAfterActionPerformed(GenericAction action)
        {
            ResetRangesIfIgnored();
        }

        private void ResetRangesAfterActionSkipped(GenericShip ship)
        {
            ResetRangesIfIgnored();
        }

        private void ResetRangesIfIgnored()
        {
            if (_rangeRestrictionsIgnored)
            {
                _rangeRestrictionsIgnored = false;
                ResetTargetLockRanges();
            }
        }

        private void UseHomingBeaconAcquireTargetLock()
        {
            if (HostShip.Owner.AnotherPlayer.Ships.Values.Any(FilterTargets))
            {
                // Offered immediately after the advanced maneuver, not deferred to combat phase end
                AskAcquireLock(null, null);
            }
            else
            {
                Triggers.FinishTrigger();
            }
        }

        private void AskAcquireLock(object sender, EventArgs e)
        {
            SelectTargetForAbility(
                selectTargetAction: AcquireLock,
                filterTargets: FilterTargets,
                getAiPriority: GetAiPriority,
                subphaseOwnerPlayerNo: HostShip.Owner.PlayerNo,
                name: HostShip.PilotInfo.PilotName,
                description: "You may spend a charge to acquire a lock on an enemy ship in your front arc at range 1-2.",
                imageSource: HostShip,
                callback: Triggers.FinishTrigger
            );
        }

        private void AcquireLock()
        {
            // The charge is spent once the lock is attempted, whether or not the lock is successful
            PayCost();

            ActionsHolder.AcquireTargetLock(HostShip, TargetShip, LockAcquiredAndFinishSelection, SelectShipSubPhase.FinishSelection);
        }

        private void LockAcquiredAndFinishSelection()
        {
            // The selection subphase must be closed on success, otherwise it stays open and the game hangs
            SelectShipSubPhase.FinishSelection();
        }

        private void PayCost()
        {
            HostUpgrade.State.SpendCharge();
        }

        private int GetAiPriority(GenericShip ship)
        {
            return 100 - HostShip.GetRangeToShip(ship);
        }


        private bool FilterTargets(GenericShip ship)
        {
            return HostShip.GetRangeToShip(ship) is >= 1 and <= 2 &&
                   HostShip.SectorsInfo.IsShipInSector(ship, ArcType.Front) &&
                   HostShip.Owner.PlayerNo != ship.Owner.PlayerNo;
        }

        private void ResetTargetLockRanges()
        {
            HostShip.SetTargetLockRange(1, 3);
        }
    }
}