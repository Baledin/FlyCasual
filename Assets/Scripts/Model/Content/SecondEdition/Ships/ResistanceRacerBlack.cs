using Abilities.SecondEdition;
using ActionsList;
using Ship;
using System;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class ResistanceRacerBlack : ResistanceRacer
    {
        public ResistanceRacerBlack() : base()
        {
            ShipAbilities.Add(new ModifiedAileronsAbility());

            ModelInfo.ModelName = "Resistance Racer Black";
        }
    }
}

namespace Abilities.SecondEdition
{
    // Before you reveal your dial, if you are not stressed, you may boost or barrel roll
    public class ModifiedAileronsAbility : GenericAbility
    {
        public override string Name => "Modified Ailerons";

        public override void ActivateAbility()
        {
            HostShip.OnManeuverIsReadyToBeRevealed += RegisterModifiedAilerons;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnManeuverIsReadyToBeRevealed -= RegisterModifiedAilerons;
        }

        private void RegisterModifiedAilerons(GenericShip ship)
        {
            if (!HostShip.IsStressed)
            {
                RegisterAbilityTrigger(TriggerTypes.OnManeuverIsRevealed, AskPerformBoostOrRoll);
            }
        }

        private void AskPerformBoostOrRoll(object sender, EventArgs e)
        {
            HostShip.AskPerformFreeAction(
                freeActions: new() { new BarrelRollAction(), new BoostAction() },
                callback: Triggers.FinishTrigger,
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: $"{Name}: You may boost or barrel roll before revealing your dial.",
                imageHolder: HostShip
            );
        }
    }
}