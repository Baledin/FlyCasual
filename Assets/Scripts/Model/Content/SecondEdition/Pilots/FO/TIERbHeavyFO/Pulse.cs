using ActionsList;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using System.Linq;
using Tokens;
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
                11,
                isLimited: true,
                abilityType: typeof(Abilities.SecondEdition.PulseAbility),
                extraUpgradeIcons: new List<UpgradeType>()
                {
                    UpgradeType.Gunner,
                    UpgradeType.Modification,
                    UpgradeType.Cannon,
                    UpgradeType.Cannon,
                    UpgradeType.Tech,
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
                showSkipButton: true,
                imageHolder: HostShip);
        }

        private void DontDoPulseAbility(object sender, EventArgs e)
        {
            SubPhases.DecisionSubPhase.ConfirmDecisionNoCallback();
            Triggers.FinishTrigger();
        }

        private bool HaveAllEnemiesFiredAlready()
        {
            return HostShip.Owner.EnemyShips.All(s => s.Value.IsAttackPerformed);
        }

        private void DoPulseAbility(object sender, EventArgs e)
        {
            int reinforceCount = HostShip.Tokens.GetTokens<GenericReinforceToken>().Count;
            if (reinforceCount == 1)
            {
                SpendReinforceToken();
            }
            else
            {
                AskToSelectReinforceToken();
            }

            List<GenericAction> actions = HostShip.GetAvailableActions();

            HostShip.AskPerformFreeAction(
                actions,
                DecisionSubPhase.ConfirmDecision,
                HostShip.PilotInfo.PilotName + ": You may perform an action",
                imageHolder: HostShip
            );
        }

        private void AskToSelectReinforceToken()
        {
            SelectReinforceTokenSubPhase selectReinforceTokenSubPhase = (SelectReinforceTokenSubPhase)Phases.StartTemporarySubPhaseNew(
                "Select Reinforce Token",
                typeof(SelectReinforceTokenSubPhase),
                Triggers.FinishTrigger
            );
            selectReinforceTokenSubPhase.DescriptionShort = "Pulse";
            selectReinforceTokenSubPhase.DescriptionLong = "Select a Reinforce token to spend";
            selectReinforceTokenSubPhase.ImageSource = HostShip;
            selectReinforceTokenSubPhase.RequiredPlayer = HostShip.Owner.PlayerNo;

            selectReinforceTokenSubPhase.AddDecision("Fore", delegate { HostShip.Tokens.SpendToken(typeof(ReinforceForeToken), delegate { }); });
            selectReinforceTokenSubPhase.AddDecision("Aft", delegate { HostShip.Tokens.SpendToken(typeof(ReinforceAftToken), delegate { }); });

            selectReinforceTokenSubPhase.Start();
        }

        private void SpendReinforceToken()
        {
            HostShip.Tokens.SpendToken(typeof(GenericReinforceToken), delegate { });
        }

        private class SelectReinforceTokenSubPhase : DecisionSubPhase
        {

        }
    }
}

