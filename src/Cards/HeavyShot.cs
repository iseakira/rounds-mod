using UnboundLib.Cards;
using UnityEngine;

namespace RoundsMod.Cards
{
    /// <summary>サンプルカード: ダメージ増、連射速度減。</summary>
    public class HeavyShot : CustomCard
    {
        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers)
        {
            gun.damage = 1.5f;
            gun.attackSpeed = 1.25f; // 攻撃間隔の倍率。大きいほど遅い
        }

        public override void OnAddCard(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
        }

        public override void OnRemoveCard()
        {
        }

        protected override string GetTitle() => "Heavy Shot";
        protected override string GetDescription() => "Hits harder, fires slower";
        protected override GameObject GetCardArt() => null;
        protected override CardInfo.Rarity GetRarity() => CardInfo.Rarity.Common;
        protected override CardThemeColor.CardThemeColorType GetTheme() => CardThemeColor.CardThemeColorType.DestructiveRed;
        public override string GetModName() => "RM";

        protected override CardInfoStat[] GetStats() => new[]
        {
            new CardInfoStat { positive = true, stat = "Damage", amount = "+50%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
            new CardInfoStat { positive = false, stat = "Attack interval", amount = "+25%", simepleAmount = CardInfoStat.SimpleAmount.notAssigned },
        };
    }
}
