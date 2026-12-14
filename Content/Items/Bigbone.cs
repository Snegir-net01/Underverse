using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System;
using Terraria.Audio;
using Terraria.Localization;
using Underverse.Content.Players;
using Underverse.Content.Global;

namespace Underverse.Content.Items
{
    public class Bigbone : ModItem // Изменено имя класса
    {
        public override string Texture => "Underverse/Assets/BIGBIGBONE";
        int k = 3;

        

        public override void SetDefaults()
        {
            Item.damage = k;
            Item.DamageType = DamageClass.Melee;
            Item.width = 50;
            Item.height = 50;
            Item.useTime = 50;
            Item.useAnimation = 50;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2;
            Item.value = 0;
            Item.rare = ItemRarityID.Red;
            //Item.UseSound = new SoundStyle();
            Item.autoReuse = true;
            Item.useTurn = false;
            Item.crit = 3;
            Item.mana = 0;
            Item.maxStack = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.None;

            // Активируем карму и игнорирование неуязвимости
            Item.GetGlobalItem<KarmaGlobalItem>().HasKarma = true;
            Item.GetGlobalItem<IgnoreIFramesGlobalItem>().IgnoresIFrames = true;
        }

        

        public override bool CanUseItem(Player player)
        {
            return player.statMana >= k;
        }

        public override bool? UseItem(Player player)
        {
            player.statMana = Math.Max(0, player.statMana - k);

            if (player.statMana <= k)
            {
                TryUsingManaPotion(player);
            }

            Lighting.AddLight(player.Center, 0.3f, 0.1f, 0.4f);
            
            SoundEngine.PlaySound(new SoundStyle("Underverse/Content/Sound/undertale-sound-effect-attack-hit") with
            {
                Volume = 0.4f,
                Pitch = -0.2f
            }, player.Center);
            
            player.manaRegenDelay = 30;

            return true;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(Mod, "KarmaInfo", "[c/AA00FF:Karma Weapon]"));
            tooltips.Add(new TooltipLine(Mod, "IFramesInfo", "[c/00AAFF:Игнор кадров неуязвимости]"));
        }

        public override void ModifyWeaponCrit(Player player, ref float crit)
        {
            crit = -10000f;
        }

        private void TryUsingManaPotion(Player player)
        {
            for (int i = 0; i < player.inventory.Length; i++)
            {
                Item item = player.inventory[i];
                if (item.stack > 0 && item.consumable && item.healMana > 0)
                {
                    int healAmount = item.healMana;
                    player.statMana += healAmount;
                    if (player.statMana > player.statManaMax2)
                        player.statMana = player.statManaMax2;

                    player.ManaEffect(healAmount);
                    item.stack--;

                    if (item.stack <= 0)
                        item.TurnToAir();

                    player.AddBuff(BuffID.ManaSickness, Player.manaSickTime);
                    break;
                }
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = Recipe.Create(Type); // Используем текущий тип предмета
            recipe.AddIngredient(ModContent.ItemType<simplebone>());

            // Исправленное условие
            recipe.AddCondition(Language.GetText("Mods.Underverse.Conditions.KillRequirement"),
                () => Main.LocalPlayer.GetModPlayer<KillCounter>().killsWithOldWeapon >= 100);

            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}