using Content;
using System.Collections.Generic;
using Upgrade;
using UpgradesList.SecondEdition;

namespace Ship.SecondEdition.JumpMaster5000
{
    public class DengarAaD : JumpMaster5000
    {
        public DengarAaD()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Dengar",
                "Armed and Dangerous",
                Faction.Scum,
                6,
                16,
                0,
                isStandardLayout: true,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.DengarPilotAbility),
                charges: 1,
                regensCharges: 1,
                extraUpgradeIcons: new List<UpgradeType>
                {
                    UpgradeType.Gunner,
                    UpgradeType.Tech,
                    UpgradeType.Modification,
                    UpgradeType.Title
                },
                tags: new List<Tags>
                {
                    Tags.BountyHunter
                },
                legality: new List<Legality> { Legality.XWA }
            );

            PilotNameCanonical = "dengar-armedanddangerous";

            MustHaveUpgrades.Add(typeof(R2G8));
            MustHaveUpgrades.Add(typeof(SynchronisedHandling));
            MustHaveUpgrades.Add(typeof(StarboardThrusters));
            MustHaveUpgrades.Add(typeof(PunishingOne));
        }
    }
}