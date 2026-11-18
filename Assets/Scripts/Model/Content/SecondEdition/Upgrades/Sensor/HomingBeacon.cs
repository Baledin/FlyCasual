using ActionsList;
using Arcs;
using Content;
using Movement;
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
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HomingBeaconAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.BeforeActionIsPerformed += RegisterHomingBeaconAbilityOnAction;
            HostShip.OnMovementFinishSuccessfully += RegisterHomingBeaconAbilityOnMovement;
        }
        public override void DeactivateAbility()
        {
            HostShip.BeforeActionIsPerformed -= RegisterHomingBeaconAbilityOnAction;
            HostShip.OnMovementFinishSuccessfully -= RegisterHomingBeaconAbilityOnMovement;
        }

        private void RegisterHomingBeaconAbilityOnMovement(GenericShip ship)
        {
            if (HostUpgrade.State.Charges > 0)
            {
                ManeuverBearing move = HostShip.GetLastManeuverBearing();

                if (move.IsAdvancedManeuver())
                {
                    Triggers.RegisterTrigger(new Trigger()
                    {
                        Name = "Homing Beacon",
                        TriggerType = TriggerTypes.OnMovementFinish,
                        EventHandler = delegate { UseHomingBeaconAcquireTargetLock(); }
                    });
                }
            }
        }

        private void RegisterHomingBeaconAbilityOnAction(GenericAction action, ref bool isFree)
        {
            if (HostUpgrade.State.Charges > 0 && action is TargetLockAction)
            {
                Triggers.RegisterTrigger(new Trigger()
                {
                    Name = "Homing Beacon",
                    TriggerType = TriggerTypes.OnActionIsPerformed,
                    EventHandler = delegate { UseHomingBeaconTargetLock(); }
                });
            }
        }

        private void UseHomingBeaconTargetLock()
        {
            AskToUseAbility(descriptionShort: "Homing Beacon",
                useByDefault: AlwaysUseByDefault,
                useAbility: UseHomingBeaconRanges,
                descriptionLong: "You may spend a charge to ignore range restrictions",
                imageHolder: HostShip,
                callback: delegate { ResetTargetLockRanges(); Triggers.FinishTrigger(); });
        }

        private void UseHomingBeaconRanges(object sender, EventArgs e)
        {
            HostUpgrade.State.SpendCharge();

            HostShip.SetTargetLockRange(0, int.MaxValue);

            DecisionSubPhase.ConfirmDecision();
        }

        private void UseHomingBeaconAcquireTargetLock()
        {
            if (HostShip.Owner.AnotherPlayer.Ships.Values.Any(FilterTargets))
            {
                RegisterAbilityTrigger(TriggerTypes.OnCombatPhaseEnd, AskAcquireLock);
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
            ActionsHolder.AcquireTargetLock(HostShip, TargetShip, PayCost, SelectShipSubPhase.FinishSelection);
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
            return HostShip.GetRangeToShip(ship) is >= 1 and <= 2 && HostShip.SectorsInfo.IsShipInSector(ship, ArcType.Front);
        }

        private void ResetTargetLockRanges()
        {
            HostShip.SetTargetLockRange(1, 3);
        }
    }

    public class HomingBeaconTargetLockAction : TargetLockAction
    {
    }
}