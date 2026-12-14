using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System;
using Terraria.Audio;
using Underverse.Content.Players;
using Underverse.Content.Global;


namespace Underverse.Content.Items
{
    public class simplebone : ModItem
    {
        public override string Texture => "Underverse/Assets/simplebone";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            
            tooltips.Add(new TooltipLine(Mod, "CritInfo", "[c/FF0000:ВСЕГДА расходует 1 ед маны даже не пытайся =)]"));
            tooltips.Add(new TooltipLine(Mod, "CritInfo", "[c/FF0000:Критический урон: обойдешься]"));
            TooltipLine jokeValue = new TooltipLine(Mod, "JokeValue", "[c/FF5555:ЭТА ХРЕНЬ И 0.00001 медной монеты не стоит АХАХАХАХА]");
            tooltips.Add(jokeValue);
            tooltips.Add(new TooltipLine(Mod, "KarmaInfo", "[c/AA00FF:карма]"));
            int kills = Main.LocalPlayer.GetModPlayer<KillCounter>().killsWithOldWeapon;
            tooltips.Add(new TooltipLine(Mod, "Kills", $"Убийств: {kills}/100"));
        }

        public override void SetDefaults()
        {
            Item.damage = 1;
            Item.DamageType = DamageClass.Melee;
            Item.width = 20;
            Item.height = 20;
            Item.useTime = 1;
            Item.useAnimation = 5;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1;
            Item.value = 0;
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = true;
            Item.crit = 0;
            Item.mana = 0;
            Item.maxStack = 1;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.None;

            // Активируем карму для этого оружия
            Item.GetGlobalItem<KarmaGlobalItem>().HasKarma = true;
            Item.GetGlobalItem<IgnoreIFramesGlobalItem>().IgnoresIFrames = true;
        }

        public override void ModifyWeaponCrit(Player player, ref float crit)
        {
            crit = -10000f;
        }

        public int CustomManaCost = 1;

        public override bool CanUseItem(Player player)
        {
            return player.statMana >= CustomManaCost;
        }

        public override bool? UseItem(Player player)
        {
            player.statMana = Math.Max(0, player.statMana - CustomManaCost);

            if (player.statMana <= 0)
            {
                TryUsingManaPotion(player);
            }

            Lighting.AddLight(player.Center, 0.3f, 0.1f, 0.4f);

            SoundEngine.PlaySound(SoundID.Item8 with
            {
                Volume = 0.4f,
                Pitch = -0.2f
            }, player.Center);

            player.manaRegenDelay = 30;

            return true;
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
            int[] allTombstones = new int[]
            {
                ItemID.GraveMarker,
                ItemID.CrossGraveMarker,
                ItemID.Headstone,
                ItemID.Gravestone,
                ItemID.Obelisk,
            };

            foreach (int tombstoneID in allTombstones)
            {
                Recipe.Create(Type)
                    .AddIngredient(tombstoneID, 1)
                    .Register();
            }
        }
    }
}