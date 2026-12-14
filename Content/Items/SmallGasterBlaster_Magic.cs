using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Underverse.Content.Players;
using Microsoft.Xna.Framework;
using Underverse.Projectiles;
using Terraria.DataStructures;


namespace Underverse.Content.Items
{
    class SmallGasterBlaster_Magic : ModItem
    {
        public override string Texture => "Underverse/Assets/GasterBlaster1";

        // Настраиваемые смещения от позиции игрока
        public int offsetX = -100; // Слева от игрока
        public int offsetY = -100; // Немного выше игрока

        public int MaxBlasters = 3;
        public override void SetDefaults()
        {
            Item.width = 5;
            Item.height = 5;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.RaiseLamp;
            Item.DamageType = DamageClass.Magic;
            Item.damage = 1;
            Item.mana = 1;
            Item.knockBack = 0f;
            Item.rare = ItemRarityID.Purple;
            Item.autoReuse = true;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true; // скрывает графику, если нужно
            Item.shoot = ModContent.ProjectileType<GasterBlasterProjectile>();
            
            Item.shootSpeed = 0f; // Не используется, так как мы сами задаём позицию
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {

            int activeCount = 0;
            foreach (Projectile proj in Main.projectile)
            {
                if (proj.active && proj.owner == player.whoAmI && proj.type == ModContent.ProjectileType<GasterBlasterProjectile>())
                    activeCount++;
            }

            if (activeCount >= MaxBlasters)
                return false;

            int slotIndex = 0;
            bool[] slotUsed = new bool[3];

            foreach (Projectile proj in Main.projectile)
            {
                if (proj.active && proj.owner == player.whoAmI && proj.type == ModContent.ProjectileType<GasterBlasterProjectile>())
                {
                    int x = (int)proj.ai[0];
                    int y = (int)proj.localAI[0];

                    // Поиск индекса, который уже используется
                    if (x == -60 && y == 0) slotUsed[0] = true;
                    if (x == 10 && y == 0) slotUsed[1] = true;
                    if (x == -30 && y == -30) slotUsed[2] = true;
                }
            }

            // Теперь ищем свободный слот
            if (slotUsed[0] == false) slotIndex = 0;
            else if (slotUsed[1] == false) slotIndex = 1;
            else if (slotUsed[2] == false) slotIndex = 2;
            else return false; // нет свободных слотов

            int[] offsetsX = { -60, 10, -30 };
            int[] offsetsY = { 0, 0, -30 };

            int offsetX = offsetsX[slotIndex];
            int offsetY = offsetsY[slotIndex];

            // Целевая позиция (куда он прилетит)
            Vector2 targetOffset = new Vector2(offsetX * player.direction, offsetY);

            // Начальная позиция — сверху
            Vector2 spawnPos = player.Center + new Vector2(0, -300f);

            int index = Projectile.NewProjectile(
                source,
                spawnPos,
                Vector2.Zero,
                ModContent.ProjectileType<GasterBlasterProjectile>(),
                damage,
                knockback,
                player.whoAmI
            );
            if (DebugState.Enabled) Main.NewText($"Blaster[{activeCount}] X={offsetX}, Y={offsetY}", Color.Cyan);

            if (index != Main.maxProjectiles)
            {
                Projectile p = Main.projectile[index];
                p.ai[0] = offsetX;
                p.ai[2] = offsetY; // теперь offsetY тут
                p.ai[1] = 0;
                p.localAI[0] = 0; // обнуляем таймер
            }

            return false;

        }
        public override void HoldItem(Player player)
        {
            // Проверка: отпущена ли ЛКМ
            if (!Main.mouseLeft || player.noItems || player.CCed)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (proj.active && proj.owner == player.whoAmI && proj.type == ModContent.ProjectileType<GasterBlasterProjectile>())
                    {
                        if (proj.ai[1] == 0)
                        {
                            proj.ai[1] = 1; // запустить выстрел
                            proj.localAI[1] = 0;
                            proj.frame = 1;
                            
                        }
                    }
                }
            }
        }
    }
}
