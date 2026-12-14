using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Underverse.Content.Global;
using Underverse.Projectiles;

namespace Underverse.Content.Items
{
    public class KarmaBullet : ModItem
    {
        public override string Texture => "Underverse/Assets/KarmaBullet";

        public override void SetDefaults()
        {
            Item.width = 8;
            Item.height = 8;

            // базовый урон боеприпаса
            Item.damage = 1;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 0f;

            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(copper: 5);

            Item.ammo = AmmoID.Bullet; // этот патрон используется оружием как пуля
            Item.shoot = ModContent.ProjectileType<KarmaBulletProj>(); // спавнит кастомный проектайл
            Item.shootSpeed = 16f; // скорость пули
            Item.GetGlobalItem<KarmaGlobalItem>().HasKarma = true;
            Item.GetGlobalItem<IgnoreIFramesGlobalItem>().IgnoresIFrames = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe(50)
                .AddIngredient(ItemID.MusketBall, 69)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
