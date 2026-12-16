using Abilities.SecondEdition;
using Content;
using Ship;
using SubPhases;
using System;
using Tokens;
using UnityEngine;
using Upgrade;

namespace UpgradesList.SecondEdition
{
    public class Wrecker : GenericUpgrade
    {
        public Wrecker() : base()
        {
            UpgradeInfo = new UpgradeCardInfo(
                name: "Wrecker",
                UpgradeType.Gunner,
                cost: 3,
                isLimited: true,
                abilityType: typeof(WreckerGunnerAbility),
                restriction: new EchoCrewUpgradeRestriction(),
                legalityInfo: new() { Legality.XWA }
            );

            Avatar = new AvatarInfo(
                Faction.Republic,
                new Vector2(249, 5),
                new Vector2(360, 360)
            );

            NameCanonical = "wreckergunner-specialoperatives";
        }
    }
}

namespace Abilities.SecondEdition
{
    /// <summary>
    /// After an enemy ship at range 0-1 defends, if it spent at least 1 green token and you are not strained, you may gain 1 strain token to assign that ship 1 strain token.
    /// </summary>
    public class WreckerGunnerAbility : GenericAbility
    {
        GenericShip enemyShip = null;

        public override void ActivateAbility()
        {
            GenericShip.OnTokenIsSpentGlobal += TrackSpentToken;
        }

        public override void DeactivateAbility()
        {
            GenericShip.OnTokenIsSpentGlobal -= TrackSpentToken;
        }

        private void TrackSpentToken(GenericShip ship, GenericToken token)
        {
            if (!Tools.IsFriendly(HostShip, ship)
                && HostShip.GetRangeToShip(ship) <= 1
                && Combat.AttackStep != CombatStep.None
                && ship == Combat.Defender
                && token.TokenColor == TokenColors.Green)
            {
                enemyShip = ship;
                RegisterAbilityTrigger(TriggerTypes.OnAttackFinish, AskStrainTarget);
            }
        }

        private void AskStrainTarget(object sender, EventArgs e)
        {
            AskToUseAbility(
               descriptionShort: HostUpgrade.UpgradeInfo.Name,
               useByDefault: NeverUseByDefault,
               useAbility: ApplyStrainToShips,
               dontUseAbility: Cleanup,
               descriptionLong: $"Gain 1 strain token to assign 1 strain to defender?",
               showSkipButton: false // we must run Cleanup to reset enemyShip
            );
        }

        private void ApplyStrainToShips(object sender, EventArgs e)
        {
            ApplyStrain(HostShip, delegate { ApplyStrain(enemyShip, Cleanup); });
        }

        private void ApplyStrain(GenericShip ship, Action callback)
        {
            ship.Tokens.AssignToken(new StrainToken(HostShip), callback);
        }

        private void Cleanup()
        {
            enemyShip = null;
            DecisionSubPhase.ConfirmDecision();
        }

        private void Cleanup(object sender, EventArgs e)
        {
            Cleanup();
        }
    }
}