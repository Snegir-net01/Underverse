using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Underverse.Content.Global;
using Underverse.Projectiles;

namespace Underverse.Content.Items
{
    public class DustKarmaBullet : ModItem
    {
        public override string Texture => "Underverse/Assets/DustKarmaBullet";

        public override void SetDefaults()
        {
            Item.width = 8;
            Item.height = 8;
            Item.channel = true;
            // базовый урон боеприпаса
            Item.damage = 6;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 0f;

            Item.consumable = true;
            Item.maxStack = 66666;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(copper: 5);

            Item.ammo = AmmoID.Bullet; // этот патрон используется оружием как пуля
            Item.shoot = ModContent.ProjectileType<DustKarmaBulletProj>(); // спавнит кастомный проектайл
            Item.shootSpeed = 16f; // скорость пули
            Item.GetGlobalItem<KarmaGlobalItem>().HasKarma = true;
            Item.GetGlobalItem<IgnoreIFramesGlobalItem>().IgnoresIFrames = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe(50)
                .AddIngredient(ItemID.MusketBall, 6666)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
