using ActionsList;
using BoardTools;
using Bombs;
using Content;
using Movement;
using SubPhases;
using System;
using System.Collections.Generic;
using Upgrade;

namespace Ship.SecondEdition.BTLS8KWing
{
    public class Jojo : BTLS8KWing
    {
        public Jojo() : base()
        {
            PilotInfo = new PilotCardInfo25(
                "Jojo",
                "Valiant Sacrifice",
                faction: Faction.Rebel,
                initiative: 2,
                cost: 11,
                loadoutValue: 14,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.JojoAbility),
                legality: new List<Legality> { Legality.XWA },
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Torpedo,
                    UpgradeType.Missile,
                    UpgradeType.Gunner,
                    UpgradeType.Crew,
                    UpgradeType.Device,
                    UpgradeType.Device,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Configuration
                }
            );
            PilotNameCanonical = "jojo-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class JojoAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.BeforeActionIsPerformed += CheckJojoAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.BeforeActionIsPerformed -= CheckJojoAbility;
        }

        private void CheckJojoAbility(GenericAction action, ref bool data)
        {
            if (action is SlamAction && !HostShip.IsBombAlreadyDropped)
            {
                RegisterAbilityTrigger(TriggerTypes.OnActionIsPerformed, AskUseAbility);
            }
        }

        private void AskUseAbility(object sender, EventArgs e)
        {
            AskToUseAbility
            (
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "Do you want to drop a bomb?",
                useByDefault: NeverUseByDefault,
                useAbility: DropBomb,
                imageHolder: HostShip
            );
        }

        private void DropBomb(object sender, EventArgs e)
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();

            HostShip.OnGetAvailableBombDropTemplatesNoConditions += AddDropTemplate;

            BombsManager.RegisterBombDropTriggerIfAvailable(
                HostShip,
                TriggerTypes.OnAbilityDirect,
                subType: UpgradeSubType.Bomb,
                isRealDrop: false
            );

            Triggers.ResolveTriggers(TriggerTypes.OnAbilityDirect, Triggers.FinishTrigger);
        }

        private void AddDropTemplate(List<ManeuverTemplate> availableTemplates, GenericUpgrade upgrade)
        {
            if (upgrade.UpgradeInfo.SubType != UpgradeSubType.Bomb) return;
            availableTemplates.Clear();
            availableTemplates.Add(new ManeuverTemplate(ManeuverBearing.ReverseStraight, ManeuverDirection.Forward,
                ManeuverSpeed.Speed1, isBombTemplate: true));
        }

    }
}