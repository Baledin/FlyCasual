using Actions;
using ActionsList;
using Arcs;
using Movement;
using Ship;
using Ship.CardInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using Tokens;
using UnityEngine;

namespace Ship
{
    namespace SecondEdition.SheathipedeIClassShuttle
    {
        public class SheathipedeIClassShuttle : GenericShip
        {
            public SheathipedeIClassShuttle() : base()
            {
                ShipInfo = new ShipCardInfo25
                (
                    "Sheathipede I-class Shuttle",
                    BaseSize.Small,
                    new FactionData
                    (
                        new Dictionary<Faction, Type>
                        {
                            { Faction.Separatists, typeof(NuteGunray) }
                        }
                    ),
                    new ShipArcsInfo
                    (
                        new ShipArcInfo(ArcType.Front, 2),
                        new ShipArcInfo(ArcType.Rear, 2)
                    ),
                    2, 4, 1,
                    new ShipActionsInfo
                    (
                        new ActionInfo(typeof(FocusAction)),
                        new ActionInfo(typeof(CoordinateAction))
                    ),
                    new ShipUpgradesInfo()
                );

                ShipImageUrl = "Ships/Nuvo-v2";

                ModelInfo = new ShipModelInfo
                (
                    "Sheathipede I-class Shuttle",
                    "standard",
                    new Vector3(-3.7f, 7.8f, 5.55f),
                    1.25f
                );

                DialInfo = new ShipDialInfo
                (
                    new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Forward, ManeuverBearing.ReverseStraight, MovementComplexity.Complex),

                    new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Normal),
                    new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Easy),
                    new ManeuverInfo(ManeuverSpeed.Speed1, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Normal),

                    new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Left, ManeuverBearing.Turn, MovementComplexity.Normal),
                    new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Easy),
                    new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Easy),
                    new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Easy),
                    new ManeuverInfo(ManeuverSpeed.Speed2, ManeuverDirection.Right, ManeuverBearing.Turn, MovementComplexity.Normal),

                    new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.Turn, MovementComplexity.Complex),
                    new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Left, ManeuverBearing.Bank, MovementComplexity.Normal),
                    new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Forward, ManeuverBearing.Straight, MovementComplexity.Easy),
                    new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.Bank, MovementComplexity.Normal),
                    new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Right, ManeuverBearing.Turn, MovementComplexity.Complex),
                    new ManeuverInfo(ManeuverSpeed.Speed3, ManeuverDirection.Forward, ManeuverBearing.KoiogranTurn, MovementComplexity.Complex),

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

                ShipIconLetter = '%';
            }
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// Network Crash: After you are destroyed, all friendly ships with Networked Calculations at range 0-2 gain 1 stress token.
    /// </summary>
    public class NetworkCrashAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnShipIsDestroyed += CrashNetwork;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnShipIsDestroyed -= CrashNetwork;
        }

        private void CrashNetwork(GenericShip ship, bool hasFled)
        {
            if (hasFled) return;

            Messages.ShowInfo($"{HostShip.PilotInfo.PilotName}: Network Crash triggered, friendly ships with Networked Calculations at range 0-2 game 1 stress token.");

            foreach (GenericShip friendlyShip in HostShip.Owner.Ships.Values.Where(s => HostShip.GetRangeToShip(s) <= 2 && HostShip != s))
            {
                friendlyShip.Tokens.AssignToken(new StressToken(HostShip), delegate { });
            }
        }
    }
}