using Abilities.SecondEdition;
using Content;
using Movement;
using Ship;
using Ship.CardInfo;
using SubPhases;
using System;
using System.Collections.Generic;

namespace Ship.SecondEdition.ResistanceRacerYellow
{
    public class ResistanceRacerYellow : ResistanceRacer.ResistanceRacer
    {
        public ResistanceRacerYellow() : base()
        {
            ShipCardInfo25 shipInfo = ShipInfo as ShipCardInfo25;
            shipInfo.ShipName = "Resistance Racer Yellow";
            shipInfo.FactionData = new FactionData(new Dictionary<Faction, Type> { { Faction.Resistance, typeof(BoKeevil) } });

            ShipAbilities.Add(new StuntFlyerAbility());

            ModelInfo.ModelName = "Resistance Racer Yellow";
        }
    }
}

namespace Abilities.SecondEdition
{
    // After you reveal a turn [[hard turn left] or [hard turn right]] maneuver, you may spend 2[charges] to perform that maneuver as a sideslip.
    public class StuntFlyerAbility : GenericAbility
    {
        public override string Name => "Stunt Flyer";

        public override void ActivateAbility()
        {
            HostShip.OnManeuverIsRevealed += RegisterStuntFlyer;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnManeuverIsRevealed -= RegisterStuntFlyer;
        }

        private void RegisterStuntFlyer(GenericShip ship)
        {
            if (HostShip.AssignedManeuver.Bearing == ManeuverBearing.Turn && HostShip.State.Charges >= 2)
            {
                RegisterAbilityTrigger(TriggerTypes.OnManeuverIsRevealed, AskPerformSideslip);
            }
        }

        private void AskPerformSideslip(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "Spend 2 charges to perform a sideslip instead?",
                useByDefault: NeverUseByDefault,
                useAbility: PerformSideslip,
                imageHolder: HostShip
            );
        }

        private void PerformSideslip(object sender, EventArgs e)
        {
            HostShip.SpendCharges(2);

            HostShip.SetAssignedManeuver(new SideslipTurnMovement(HostShip.AssignedManeuver.Speed, HostShip.AssignedManeuver.Direction, ManeuverBearing.SideslipTurn, MovementComplexity.Normal));

            DecisionSubPhase.ConfirmDecision();
        }
    }
}