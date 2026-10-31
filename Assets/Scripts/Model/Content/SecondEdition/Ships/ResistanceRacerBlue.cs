using Abilities.SecondEdition;
using Actions;
using ActionsList;
using Arcs;
using Movement;
using Ship.CardInfo;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ship.SecondEdition.ResistanceRacerBlue
{
    public class ResistanceRacerBlue : GenericShip
    {
        public ResistanceRacerBlue() : base()
        {
            ShipInfo = new ShipCardInfo25
            (
                shipName: "Resistance Racer Blue",
                baseSize: BaseSize.Small,
                factionData: new FactionData
                (
                    new Dictionary<Faction, Type>
                    {
                        { Faction.Resistance, typeof(TorraDoza) }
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

            ShipAbilities.Add(new MadeForSpeedAbility());

            ModelInfo = new ShipModelInfo
            (
                "Resistance Racer Blue",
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
    // After you perform a [SLAM] action, if you fully executed the maneuver, you may perform a red [boost] or red [roll] action.
    public class MadeForSpeedAbility : GenericAbility
    {
        public override string Name => "Made for Speed";

        public override void ActivateAbility()
        {
            HostShip.OnSlam += RegisterMadeForSpeed;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnSlam -= RegisterMadeForSpeed;
        }

        private void RegisterMadeForSpeed()
        {
            if (HostShip.CheckSuccessOfManeuver())
            {
                RegisterAbilityTrigger(TriggerTypes.OnSlam, AskPerformRedAction);
            }
        }

        private void AskPerformRedAction(object sender, EventArgs e)
        {
            List<GenericAction> actions = new()
            {
                new BoostAction() { Color = ActionColor.Red },
                new BarrelRollAction() { Color = ActionColor.Red }
            };

            HostShip.AskPerformFreeAction(
                freeActions: actions,
                callback: Triggers.FinishTrigger,
                descriptionShort: Name,
                descriptionLong: $"You may perform a red Boost or red Barrel Roll action.",
                imageHolder: HostShip
            );
        }
    }
}