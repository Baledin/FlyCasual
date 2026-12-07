using Abilities.SecondEdition;
using Arcs;
using Content;
using Ship;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class Tormentor : TIERbHeavyFO
    {
        public Tormentor() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Tormentor",
                "Skilful Marksman",
                Faction.FirstOrder,
                5,
                13,
                20,
                isLimited: true,
                abilityType: typeof(TormentorAbility),
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Talent,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Gunner,
                    UpgradeType.Tech,
                    UpgradeType.Modification,
                    UpgradeType.Configuration
                },
                tags: new List<Tags>
                {
                    Tags.Tie
                },
                legality: new List<Legality> { Legality.XWA }
            );
            PilotNameCanonical = "tormentor-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class TormentorAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnCheckIsForbiddenWeapon += CheckTormentorConditions;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnCheckIsForbiddenWeapon -= CheckTormentorConditions;
        }

        private void CheckTormentorConditions(GenericShip ship, IShipWeapon weapon, ref bool isForbidden)
        {
            bool isBullseyeWeapon = weapon.WeaponInfo.ArcRestrictions.Contains(ArcType.Bullseye);

            bool inTurretArc = HostShip.ArcsInfo.HasShipInTurretArc(Combat.Defender);

            bool atRange2 = HostShip.GetRangeToShip(Combat.Defender) == 2;

            if (isBullseyeWeapon && inTurretArc && atRange2)
            {
                int range = 2;
                isForbidden = false;
                HostShip.CallUpdateWeaponRange(weapon, ref range, ref range, Combat.Defender);

            }
        }


    }
}