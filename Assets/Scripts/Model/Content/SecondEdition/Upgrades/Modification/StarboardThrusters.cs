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
    public class StarboardThrusters : GenericUpgrade
    {
        public StarboardThrusters()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Starboard Thrusters",
                UpgradeType.Modification,
                cost: 2,
                charges: 2,
                abilityType: typeof(Abilities.SecondEdition.StarboardThrustersAbility),
                legalityInfo: new List<Legality> { Legality.XWA }
            );
            IsHidden = true;
        }
    }
}

namespace Abilities.SecondEdition
{
    // After you reveal a left turn or Segnor's Loop maneuver, you may spend 1 charge.
    // If you do, decrease the difficulty of that maneuver.
    // After you execute a white Segnor's Loop, gain 1 strain token.
    public class StarboardThrustersAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnManeuverIsRevealed += CheckManeuverForAbility;
            HostShip.OnMovementFinish += CheckWhiteSegnorsLoop;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnManeuverIsRevealed -= CheckManeuverForAbility;
            HostShip.OnMovementFinish -= CheckWhiteSegnorsLoop;
        }

        private void CheckManeuverForAbility(GenericShip ship)
        {
            if (HostShip.AssignedManeuver != null
                && HostUpgrade.State.Charges > 0
                && IsLeftTurnOrSegnorsLoop(HostShip.AssignedManeuver)
                && HostShip.AssignedManeuver.ColorComplexity != MovementComplexity.None
            )
            {
                RegisterAbilityTrigger(TriggerTypes.OnManeuverIsRevealed, AskToDecreaseDifficulty);
            }
        }

        private bool IsLeftTurnOrSegnorsLoop(GenericMovement movement)
        {
            return (movement.Bearing == ManeuverBearing.Turn && movement.Direction == ManeuverDirection.Left)
                || IsSegnorsLoop(movement);
        }

        private void AskToDecreaseDifficulty(object sender, EventArgs e)
        {
            AskToUseAbility(
                HostUpgrade.UpgradeInfo.Name,
                NeverUseByDefault,
                UseDecreaseDifficulty,
                descriptionLong: "Do you want to spend 1 charge to decrease the difficulty of this maneuver?",
                imageHolder: HostUpgrade
            );
        }

        private void UseDecreaseDifficulty(object sender, EventArgs e)
        {
            HostUpgrade.State.SpendCharge();

            HostShip.AssignedManeuver.ColorComplexity = GenericMovement.ReduceComplexity(HostShip.AssignedManeuver.ColorComplexity);
            // Update revealed dial in UI
            Roster.UpdateAssignedManeuverDial(HostShip, HostShip.AssignedManeuver);

            DecisionSubPhase.ConfirmDecision();
        }

        private void CheckWhiteSegnorsLoop(GenericShip ship)
        {
            if (HostShip.AssignedManeuver != null
                && IsSegnorsLoop(HostShip.AssignedManeuver)
                && HostShip.AssignedManeuver.ColorComplexity == MovementComplexity.Normal
            )
            {
                RegisterAbilityTrigger(TriggerTypes.OnMovementFinish, GainStrain);
            }
        }

        private void GainStrain(object sender, EventArgs e)
        {
            HostShip.Tokens.AssignToken(new StrainToken(HostShip), Triggers.FinishTrigger);
        }

        private bool IsSegnorsLoop(GenericMovement movement)
        {
            return movement.Bearing == ManeuverBearing.SegnorsLoop
                || movement.Bearing == ManeuverBearing.SegnorsLoopUsingTurnTemplate;
        }
    }
}
