using Content;
using Movement;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class SynchronisedHandling : GenericUpgrade
    {
        public SynchronisedHandling() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Synchronised Handling",
                UpgradeType.Tech,
                cost: 0,
                charges: 1,
                abilityType: typeof(Abilities.SecondEdition.SynchronisedHandlingAbility),
                legalityInfo: new List<Legality> { Legality.XWA }
            );
            IsHidden = true;
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// Before you engage you may spend 1 charge to gain a Calculate token.
    /// After you fully execute a left-hand turn, left hand bank or Segnor's Loop maneuver, recover one charge.
    /// </summary>
    public class SynchronisedHandlingAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnCombatActivation += RegisterCalculateTrigger;
            HostShip.OnMovementFinishSuccessfully += CheckRecoverCharge;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnCombatActivation -= RegisterCalculateTrigger;
            HostShip.OnMovementFinishSuccessfully -= CheckRecoverCharge;
        }

        private void RegisterCalculateTrigger(GenericShip ship)
        {
            if (HostUpgrade.State.Charges > 0)
            {
                RegisterAbilityTrigger(TriggerTypes.OnCombatActivation, AskToGainCalculate);
            }
        }

        private void AskToGainCalculate(object sender, EventArgs e)
        {
            AskToUseAbility(
                HostUpgrade.UpgradeInfo.Name,
                NeverUseByDefault,
                UseAbility,
                descriptionLong: "Do you want to spend 1 charge to gain a Calculate token?",
                imageHolder: HostUpgrade
            );
        }

        private void UseAbility(object sender, EventArgs e)
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();

            HostUpgrade.State.SpendCharge();
            HostShip.Tokens.AssignToken(typeof(CalculateToken), Triggers.FinishTrigger);
        }

        private void CheckRecoverCharge(GenericShip ship)
        {
            if (IsQualifyingManeuver() && HostUpgrade.State.Charges < HostUpgrade.UpgradeInfo.Charges)
            {
                Messages.ShowInfo($"{HostUpgrade.UpgradeInfo.Name}: {HostShip.PilotInfo.PilotName} recovers 1 charge");
                HostUpgrade.State.RestoreCharge();
            }
        }

        private bool IsQualifyingManeuver()
        {
            if (HostShip.AssignedManeuver.Direction != ManeuverDirection.Left) return false;

            return HostShip.AssignedManeuver.Bearing is ManeuverBearing.Turn or ManeuverBearing.Bank or ManeuverBearing.SegnorsLoop;
        }
    }
}
