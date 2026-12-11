using Abilities.SecondEdition;
using ActionsList;
using Content;
using SubPhases;
using System;
using Tokens;
using Upgrade;

namespace Ship.SecondEdition.ResistanceRacer
{
    public class FreyaFenris : ResistanceRacerRed
    {
        public FreyaFenris() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Freya Fenris",
                pilotTitle: "Red Ace",
                faction: Faction.Resistance,
                initiative: 4,
                cost: 9,
                loadoutValue: 10,
                isLimited: true,
                abilityType: typeof(FreyaFenrisAbility),
                charges: 2,
                extraUpgradeIcons: new()
                {
                    UpgradeType.Talent,
                    UpgradeType.Astromech,
                    UpgradeType.Modification,
                    UpgradeType.Modification,
                    UpgradeType.Missile,
                    UpgradeType.Tech
                },
                legality: new() { Legality.XWA }
            );

            PilotNameCanonical = "freyafenris-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    public class FreyaFenrisAbility : GenericAbility
    {
        // At the start of the Engagement Phase, if you are stressed, you may spend 1[charge]. If you do, you may remove 1 stress token to perform a [roll] action.

        public override void ActivateAbility()
        {
            Phases.Events.OnCombatPhaseStart_Triggers += CheckStress;
        }

        public override void DeactivateAbility()
        {
            Phases.Events.OnCombatPhaseStart_Triggers -= CheckStress;
        }

        private void CheckStress()
        {
            if (HostShip.IsStressed && HostShip.State.Charges > 0)
            {
                RegisterAbilityTrigger(TriggerTypes.OnCombatPhaseStart, RegisterAskSpendCharge);
            }
        }

        private void RegisterAskSpendCharge(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "Spend 1 charge to remove 1 stress and perform a roll action?",
                useByDefault: AlwaysUseByDefault,
                useAbility: SpendCharge,
                imageHolder: HostShip
            );
        }

        private void SpendCharge(object sender, EventArgs e)
        {
            HostShip.SpendCharge();
            HostShip.Tokens.RemoveToken(HostShip.Tokens.GetToken<StressToken>(), PerformBarrelRollAction);
        }

        private void PerformBarrelRollAction()
        {
            // At the start of the Engagement Phase another ship may be active
            Selection.ChangeActiveShip(HostShip);

            HostShip.AskPerformFreeAction(
                freeAction: new BarrelRollAction() { HostShip = HostShip },
                callback: DecisionSubPhase.ConfirmDecision,
                descriptionShort: HostShip.PilotInfo.PilotName,
                descriptionLong: "You may perform a barrel roll action.",
                imageHolder: HostShip,
                isForced: true
            );
        }
    }
}