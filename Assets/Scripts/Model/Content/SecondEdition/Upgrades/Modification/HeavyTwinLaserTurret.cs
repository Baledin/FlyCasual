using Abilities.SecondEdition;
using Content;
using Ship;
using Ship.SecondEdition.BTLS8KWing;
using System;
using System.Collections.Generic;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class HeavyTwinLaserTurret : GenericUpgrade
    {
        public HeavyTwinLaserTurret() : base()
        {
            UpgradeInfo = new(
                name: "Heavy Twin Laser Turret",
                type: UpgradeType.Modification,
                cost: 5,
                isLimited: true,
                restriction: new ShipRestriction(typeof(BTLS8KWing)),
                abilityType: typeof(HeavyTwinLaserTurretAbility),
                legalityInfo: new List<Legality>() { Legality.XWA }
            );
        }
    }
}

namespace Abilities.SecondEdition
{
    public class HeavyTwinLaserTurretAbility : GenericAbility
    {
        // While you perform a primary attack at range 2-3, you may roll 1 additional die. If you do and the attack hits, the defender suffers 1[hit] damage, then cancel all dice results; if the attack misses, you may perform the same attack as a bonus attack against the same target

        public override void ActivateAbility()
        {
            HostShip.OnAttackStartAsAttacker += RegisterUseAbility;
        }

        public override void DeactivateAbility()
        {
            HostShip.OnAttackStartAsAttacker -= RegisterUseAbility;
        }

        private void RegisterUseAbility()
        {
            IsAbilityUsed = false;

            if (Combat.ShotInfo.Range is >= 2 and <= 3)
                RegisterAbilityTrigger(TriggerTypes.OnAttackStart, AskUseAbility);
        }

        private void AskUseAbility(object sender, EventArgs e)
        {
            AskToUseAbility(
                descriptionShort: HostUpgrade.UpgradeInfo.Name,
                descriptionLong: "Gain an extra attack die? If you do and the attack hits, the defender suffers 1 hit damage, then cancel all dice results;\nIf the attack misses, you may perform the same attack as a bonus attack against the same target.",
                useByDefault: AlwaysUseByDefault,
                useAbility: UseTurret,
                imageHolder: HostUpgrade,
                requiredPlayer: HostShip.Owner.PlayerNo
            );
        }

        private void UseTurret(object sender, EventArgs e)
        {
            IsAbilityUsed = true;

            HostShip.AfterGotNumberOfAttackDice += AddAttackDie;
            HostShip.OnAttackHitAsAttacker += CancelHits;
            HostShip.OnAttackMissedAsAttacker += RegisterBonusAttack;
        }

        private void AddAttackDie(ref int count)
        {
            count++;
            HostShip.AfterGotNumberOfAttackDice -= AddAttackDie;
        }

        private void CancelHits()
        {
            HostShip.OnAttackHitAsAttacker -= CancelHits;

            // TODO
        }

        private void RegisterBonusAttack()
        {
            HostShip.OnAttackMissedAsAttacker -= RegisterBonusAttack;
            HostShip.OnCombatCheckExtraAttack += AddBonusAttack;
        }

        private void AddBonusAttack(GenericShip ship)
        {
            HostShip.OnCombatCheckExtraAttack -= AddBonusAttack;

        }
    }
}