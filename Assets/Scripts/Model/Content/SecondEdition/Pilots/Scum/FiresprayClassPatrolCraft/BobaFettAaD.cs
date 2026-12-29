using Abilities.SecondEdition;
using Actions;
using ActionsList;
using Content;
using Ship;
using System;
using System.Collections.Generic;
using Upgrade;
using UpgradesList.SecondEdition;

namespace Ship.SecondEdition.FiresprayClassPatrolCraft
{
    public class BobaFettAaD : FiresprayClassPatrolCraft
    {
        public BobaFettAaD() : base()
        {
            PilotInfo = new PilotCardInfo25(
                pilotName: "Boba Fett",
                pilotTitle: "Armed and Dangerous",
                faction: Faction.Scum,
                initiative: 5,
                cost: 18,
                loadoutValue: 0,
                isLimited: true,
                abilityType: typeof(BobaFettAaDAbility),
                extraUpgradeIcons: new List<UpgradeType>
                {
                        UpgradeType.Sensor,
                        UpgradeType.Gunner,
                        UpgradeType.Device,
                        UpgradeType.Title
                },
                isStandardLayout: true,
                tags: new List<Tags> { Tags.BountyHunter },
                skinName: "Boba Fett",
                legality: new List<Legality> { Legality.XWA }
            );

            MustHaveUpgrades.Add(typeof(HomingBeacon));
            MustHaveUpgrades.Add(typeof(FennecShandGunner));
            MustHaveUpgrades.Add(typeof(SeismicCharges));
            MustHaveUpgrades.Add(typeof(SlaveISep));

            PilotNameCanonical = "bobafett-armedanddangerous";

            ShipInfo.ActionIcons.RemoveActions(typeof(ReinforceAction));
            ShipInfo.ActionIcons.AddLinkedAction(new LinkedActionInfo(typeof(BoostAction), typeof(TargetLockAction), ActionColor.Red));
        }
    }
}

namespace Abilities.SecondEdition
{
    public class BobaFettAaDAbility : GenericAbility
    {
        GenericShip _bonusAttackTarget;
        bool _hasActivated = false;
        bool _hasPerformedBonusAttack = false;

        public override void ActivateAbility()
        {
            GenericShip.OnAttackFinishGlobal += CheckBobaFettAaDAbility;
            Phases.Events.OnRoundEnd += ResetFlags;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnAttackFinishGlobal -= CheckBobaFettAaDAbility;
            Phases.Events.OnRoundEnd -= ResetFlags;
        }

        private void CheckBobaFettAaDAbility(GenericShip ship)
        {
            if (Combat.Defender.Owner.PlayerNo == HostShip.Owner.PlayerNo &&
                Combat.Attacker.Owner.PlayerNo != HostShip.Owner.PlayerNo &&
                ActionsHolder.HasTargetLockOn(HostShip, Combat.Attacker) &&
                Combat.Defender != HostShip &&
                !_hasActivated && !_hasPerformedBonusAttack &&
                !HostShip.IsCannotAttackSecondTime)
            {
                _hasActivated = HostShip.IsAttackPerformed;
                _bonusAttackTarget = Combat.Attacker;
                HostShip.OnCombatCheckExtraAttack += RegisterBobaFettAaDAbility;
            }
        }

        private void RegisterBobaFettAaDAbility(GenericShip ship)
        {
            HostShip.OnCombatCheckExtraAttack -= RegisterBobaFettAaDAbility;

            RegisterAbilityTrigger(TriggerTypes.OnCombatCheckExtraAttack, UseBobaFettAaDAbility);
        }

        private void UseBobaFettAaDAbility(object sender, EventArgs e)
        {
            Messages.ShowInfo(
                $"{HostShip.PilotInfo.PilotName} can perform a bonus attack against {_bonusAttackTarget.PilotInfo.PilotName}.");

            Combat.StartSelectAttackTarget
            (
                HostShip,
                Cleanup,
                IsPrimaryWeaponShot,
                HostShip.PilotInfo.PilotName,
                $"You may perform a bonus attack against {_bonusAttackTarget.PilotInfo.PilotName}.",
                HostShip
            );
        }

        public void ResetFlags()
        {
            _hasActivated = false;
            _hasPerformedBonusAttack = false;
        }

        private bool IsPrimaryWeaponShot(GenericShip ship, IShipWeapon weapon, bool isSilent)
        {
            if (weapon.WeaponType == WeaponTypes.PrimaryWeapon && ship == _bonusAttackTarget)
            {
                return true;
            }
            else if (weapon.WeaponType != WeaponTypes.PrimaryWeapon)
            {
                Messages.ShowError(
                    $"{HostShip.PilotInfo.PilotName}'s bonus attack must be performed using primary weapon");
                return false;
            }
            else
            {
                Messages.ShowError(
                    $"{HostShip.PilotInfo.PilotName}'s bonus attack must target {_bonusAttackTarget.PilotInfo.PilotName}");
                return false;
            }
        }

        private void Cleanup()
        {
            _bonusAttackTarget = null;

            // If the bonus attacked occurred prior to activation, this lets Boba get their normal activation
            HostShip.IsAttackPerformed = _hasActivated;

            //if bonus attack was skipped, allow bonus attacks again
            if (HostShip.IsAttackSkipped)
            {
                _hasPerformedBonusAttack = false;
                HostShip.IsCannotAttackSecondTime = false;
            }
            else
            {
                _hasPerformedBonusAttack = true;
                HostShip.IsCannotAttackSecondTime = true;
            }
            Triggers.FinishTrigger();
        }
    }
}