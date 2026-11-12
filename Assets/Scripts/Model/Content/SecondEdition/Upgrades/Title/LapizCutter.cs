using ActionsList;
using Content;
using Ship.SecondEdition.SheathipedeClassShuttle;
using Upgrade;

namespace UpgradesList
{
    public class LapizCutter : GenericUpgrade
    {
        public LapizCutter() : base()
        {
            UpgradeInfo = new(
                name: "Lapiz Cutter",
                type: UpgradeType.Title,
                cost: 0,
                isLimited: true,
                addSlot: new(UpgradeType.Crew),
                forbidSlot: UpgradeType.TacticalRelay,
                addAction: new(typeof(JamAction), source: this),
                restrictions: new(new FactionRestriction(Faction.Separatists), new ShipRestriction(typeof(SheathipedeClassShuttle))),
                legalityInfo: new() { Legality.XWA }
            );

            NameCanonical = "lapizcutter-specialoperatives";
        }
    }
}