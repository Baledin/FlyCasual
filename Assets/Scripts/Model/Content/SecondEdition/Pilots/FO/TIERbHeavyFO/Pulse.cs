using ActionsList;
using Content;
using Ship;
using System;
using System.Collections.Generic;
using System.Linq;
using Upgrade;

namespace Ship.SecondEdition.TIERbHeavyFO
{
    public class Pulse : TIERbHeavyFO
    {
        public Pulse() : base()
        {
            PilotInfo = new PilotCardInfo25
            (
                "Pulse",
                "Fierce Opportunist",
                Faction.FirstOrder,
                3,
                10,
                12,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.PulseAbility),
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
                seImageNumber: 100,
                legality: new List<Legality> { Legality.XWA }
            );
            PilotNameCanonical = "pulse-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class PulseAbility : GenericAbility
    {
        public override void ActivateAbility()
        {
            HostShip.OnCombatActivation += PulseActionEffect;
        }
        public override void DeactivateAbility()
        {
            HostShip.OnCombatActivation -= PulseActionEffect;
        }

        private void PulseActionEffect(GenericShip ship)
        {
            if (!HostShip.IsReinforced || HostShip.IsStressed) return;

            RegisterAbilityTrigger(TriggerTypes.OnCombatActivation, AskToUsePulseAbility);

        }

        private void AskToUsePulseAbility(object sender, EventArgs e)
        {
            AskToUseAbility(descriptionShort: "Pulse",
                descriptionLong: "You may spend your Reinforce token to perform an action",
                useByDefault: HaveAllEnemiesFiredAlready,
                useAbility: DoPulseAbility,
                dontUseAbility: DontDoPulseAbility,
                showAlwaysUseOption: false,
                showSkipButton: false,
                imageHolder: HostShip);
        }

        private void DontDoPulseAbility(object sender, EventArgs e)
        {
            SubPhases.DecisionSubPhase.ConfirmDecisionNoCallback();
            Triggers.FinishTrigger();
        }

        private bool HaveAllEnemiesFiredAlready()
        {
            return HostShip.Owner.EnemyShips.All(s => s.Value.PilotInfo.Initiative > HostShip.PilotInfo.Initiative);
        }

        private void DoPulseAbility(object sender, EventArgs e)
        {
            SubPhases.DecisionSubPhase.ConfirmDecisionNoCallback();

            HostShip.Tokens.RemoveToken(
                HostShip.Tokens.HasToken(typeof(Tokens.ReinforceForeToken))
                    ? typeof(Tokens.ReinforceForeToken)
                    : typeof(Tokens.ReinforceAftToken),
                delegate
                {
                    List<GenericAction> actions = HostShip.GetAvailableActions();

                    HostShip.AskPerformFreeAction(
                        actions,
                        Triggers.FinishTrigger,
                        HostShip.PilotInfo.PilotName + ": You may perform an action",
                        imageHolder: HostShip
                    );
                }
            );
        }
    }
}