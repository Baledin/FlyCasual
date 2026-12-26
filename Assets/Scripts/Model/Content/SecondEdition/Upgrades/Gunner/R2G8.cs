using System;
using System.Collections.Generic;
using Content;
using Ship;
using SubPhases;
using Tokens;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class R2G8 : GenericUpgrade
    {
        public R2G8()
        {
            UpgradeInfo = new UpgradeCardInfo(name: "R2-G8",
                type: UpgradeType.Gunner,
                cost: 0,
                charges: 2,
                regensCharges: true,
                regensChargesCount: 1,
                abilityType: typeof(Abilities.SecondEdition.R2G8Ability),
                restriction: new FactionRestriction(Faction.Scum),
                legalityInfo: new List<Legality>{ Legality.XWA }
            );
            IsHidden = true;
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// After you perform a primary attack that hits, you may spend 2 charges to choose an enemy ship at range 0-1 of the defender. If you do, that ship gains a strain token.
    /// </summary>
    public class R2G8Ability : GenericAbility
    {
        private GenericShip _defender;

        public override void ActivateAbility()
        {
            HostShip.OnAttackHitAsAttacker += CheckAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnAttackHitAsAttacker -= CheckAbility;
        }

        private void CheckAbility()
        {
            if (HostUpgrade.State.Charges < 2) return;
            if (Combat.ChosenWeapon is not PrimaryWeaponClass) return;

            _defender = Combat.Defender;
            RegisterAbilityTrigger(TriggerTypes.OnAttackHit, AskToUse);
        }

        private void AskToUse(object sender, EventArgs e)
        {
            AskToUseAbility(
                HostUpgrade.UpgradeInfo.Name,
                AlwaysUseByDefault,
                UseAbility,
                descriptionLong: "Do you want to spend 2 Charges to give an enemy ship at range 0-1 of the defender a strain token?",
                imageHolder: HostUpgrade
            );
        }

        private void UseAbility(object sender, EventArgs e)
        {
            DecisionSubPhase.ConfirmDecisionNoCallback();

            SelectTargetForAbility(
                AssignStrain,
                FilterTargets,
                GetAiPriority,
                HostShip.Owner.PlayerNo,
                HostUpgrade.UpgradeInfo.Name,
                "Choose an enemy ship at range 0-1 of the defender to gain a Strain token",
                HostUpgrade
            );
        }

        private void AssignStrain()
        {
            SelectShipSubPhase.FinishSelectionNoCallback();

            HostUpgrade.State.SpendCharges(2);

            Messages.ShowInfo($"{HostUpgrade.UpgradeInfo.Name}: {TargetShip.PilotInfo.PilotName} gains Strain token");
            TargetShip.Tokens.AssignToken(new StrainToken(HostShip), Triggers.FinishTrigger);

            _defender = null;
        }

        private bool FilterTargets(GenericShip ship)
        {
            if (Tools.IsFriendly(HostShip, ship)) return false;
            if (ship == _defender) return true;
            return _defender.GetRangeToShip(ship) <= 1;
        }

        private int GetAiPriority(GenericShip ship)
        {
            return 100;
        }
    }
}