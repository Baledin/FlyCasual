using Abilities.SecondEdition;
using Actions;
using ActionsList;
using Arcs;
using Movement;
using Ship;
using Ship.CardInfo;
using SubPhases;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ship.SecondEdition.ResistanceRacerYellow
{
    public class ResistanceRacerYellow : GenericShip
    {
        public ResistanceRacerYellow() : base()
        {
            ShipInfo = new ShipCardInfo25
            (
                shipName: "Resistance Racer Yellow",
                baseSize: BaseSize.Small,
                factionData: new FactionData
                (
                    new Dictionary<Faction, Type>
                    {
                        { Faction.Resistance, typeof(BoKeevil) }
                    }
                ),
                arcInfo: new ShipArcsInfo(ArcType.Front, 2),
                agility: 2,
                hull: 6,
                shields: 0,
                actionIcons: new ShipActionsInfo
                (
                    new ActionInfo(typeof(FocusAction)),
                    new ActionInfo(typeof(EvadeAction)),
                    new ActionInfo(typeof(BarrelRollAction)),
                    new ActionInfo(typeof(SlamAction))
                ),
                upgradeIcons: new ShipUpgradesInfo()
            );

            ShipAbilities.Add(new StuntFlyerAbility());

            ModelInfo = new ShipModelInfo
            (
                "Resistance Racer Yellow",
                "Default",
                new Vector3(-3.8f, 7.5f, 5.55f),
                1.6f
            );

            DialInfo = new ShipDialInfo
            (
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Left, ManeuverBearing.Turn, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Right, ManeuverBearing.Turn, MovementComplexity.Normal),

                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Left, ManeuverBearing.Turn, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Easy),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Right, ManeuverBearing.Turn, MovementComplexity.Normal),

                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.Turn, MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Normal),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.Turn, MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.TallonRoll, MovementComplexity.Complex),
                new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.TallonRoll, MovementComplexity.Complex),

                new ManeuverInfo(ManeuverSpeed.Speed4, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Complex)
            );

            SoundInfo = new ShipSoundInfo
            (
                new List<string>()
                {
                    "XWing-Fly1",
                    "XWing-Fly2",
                    "XWing-Fly3"
                },
                "XWing-Laser", 2
            );

            ShipIconLetter = '¥';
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