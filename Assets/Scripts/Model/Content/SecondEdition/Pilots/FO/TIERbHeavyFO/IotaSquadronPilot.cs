using Content;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class IotaSquadronPilot : TIERbHeavyFO
    {
        public IotaSquadronPilot() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Iota Squadron Pilot",
                "",
                Faction.FirstOrder,
                2,
                9,
                9,
                extraUpgradeIcons: new List<UpgradeType>()
                {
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

            PilotNameCanonical = "iotasquadronpilot-specialoperatives";
        }
    }
}