using BoardTools;
using Content;
using Ship;
using SubPhases;
using System;
using System.Collections.Generic;
using UnityEngine;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class NiteOwlSentries : GenericUpgrade
    {
        public NiteOwlSentries()
        {
            UpgradeInfo = new UpgradeCardInfo(
                "Nite Owl Sentries",
                UpgradeType.Crew,
                cost: 0,
                restriction: new FactionRestriction(Faction.Scum),
                abilityType: typeof(Abilities.SecondEdition.NiteOwlSentriesAbility),
                charges: 3,
                regensCharges: true
            );
            IsHidden = true;
        }
    }
}

namespace Abilities.SecondEdition
{
    // During the System Phase, you may spend three charges.
    // At the end of the Activation Phase, if this upgrade has no active charges, each enemy ship at range 0-1 of you
    // rolls 1 attack die. On a hit or crit result it suffers 1 hit.
    public class NiteOwlSentriesAbility : GenericAbility
    {
        private const int ChargesToSpend = 3;

        public override void ActivateAbility()
        {
            HostShip.OnSystemsPhaseStart += RegisterSpendCharges;
            Phases.Events.OnActivationPhaseEnd_Triggers += CheckEndOfActivation;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnSystemsPhaseStart -= RegisterSpendCharges;
            Phases.Events.OnActivationPhaseEnd_Triggers -= CheckEndOfActivation;
        }

        // SYSTEM PHASE

        private void RegisterSpendCharges(GenericShip ship)
        {
            if (HostUpgrade.State.Charges >= ChargesToSpend)
            {
                RegisterAbilityTrigger(TriggerTypes.OnSystemsPhaseStart, AskToSpendCharges);
            }
        }

        private void AskToSpendCharges(object sender, EventArgs e)
        {
            AskToUseAbility(
                HostUpgrade.UpgradeInfo.Name,
                NeverUseByDefault,
                SpendCharges,
                descriptionLong: "Do you want to spend 3 charges? At the end of the Activation Phase, if this upgrade has no active charges, each enemy ship at range 0-1 rolls 1 attack die.",
                imageHolder: HostUpgrade
            );
        }

        private void SpendCharges(object sender, EventArgs e)
        {
            HostUpgrade.State.SpendCharges(ChargesToSpend);

            // ConfirmDecision (not the NoCallback variant) resolves the trigger, otherwise the game waits forever
            DecisionSubPhase.ConfirmDecision();
        }

        // END OF ACTIVATION PHASE

        private void CheckEndOfActivation()
        {
            if (HostUpgrade.State.Charges == 0)
            {
                RegisterAbilityTrigger(TriggerTypes.OnActivationPhaseEnd, AskRollForEnemies);
            }
        }

        private void AskRollForEnemies(object sender, EventArgs e)
        {
            List<GenericShip> enemies = Board.GetShipsAtRange(HostShip, new Vector2(0, 1), Team.Type.Enemy);
            if (enemies.Count == 0)
            {
                Triggers.FinishTrigger();
                return;
            }

            RollForNextEnemy(enemies, 0, Triggers.FinishTrigger);
        }

        private void RollForNextEnemy(List<GenericShip> enemies, int index, Action callback)
        {
            if (index >= enemies.Count)
            {
                Selection.ActiveShip = HostShip;
                callback();
                return;
            }

            GenericShip enemy = enemies[index];

            PerformEnemyDiceCheck(
                enemy,
                () => FinishEnemyRoll(enemy),
                () => RollForNextEnemy(enemies, index + 1, callback)
            );
        }

        // Same as PerformDiceCheck, but the enemy ship's owner rolls and confirms the die
        private void PerformEnemyDiceCheck(GenericShip enemy, Action finish, Action callback)
        {
            Phases.CurrentSubPhase.Pause();

            Selection.ActiveShip = enemy;

            AbilityDiceCheck subphase = Phases.StartTemporarySubPhaseNew<AbilityDiceCheck>(
                HostUpgrade.UpgradeInfo.Name + ": " + enemy.PilotInfo.PilotName + " rolls 1 attack die",
                callback
            );

            subphase.RequiredPlayer = enemy.Owner.PlayerNo;
            subphase.DiceKind = DiceKind.Attack;
            subphase.DiceCount = 1;
            subphase.AfterRoll = delegate { AfterEnemyRoll(finish); };

            subphase.Start();
        }

        private void AfterEnemyRoll(Action finish)
        {
            AbilityDiceCheck subphase = Phases.CurrentSubPhase as AbilityDiceCheck;
            subphase.HideDiceResultMenu();
            DiceCheckRoll = subphase.CurrentDiceRoll;

            finish();
        }

        private void FinishEnemyRoll(GenericShip enemy)
        {
            if (DiceCheckRoll.Successes > 0)
            {
                DealDamageToShip(enemy, 1, false, AbilityDiceCheck.ConfirmCheck);
            }
            else
            {
                AbilityDiceCheck.ConfirmCheck();
            }
        }
    }
}