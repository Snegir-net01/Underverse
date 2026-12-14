using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Underverse.Content.Items;
using Microsoft.Xna.Framework;

namespace Underverse.Content.Players
{
    public class KillCounter : ModPlayer
    {
        public int killsWithOldWeapon;

        // Правильная сигнатура метода для tModLoader 1.4.4+
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.life <= 0 && item.type == ModContent.ItemType<simplebone>())
            {
                killsWithOldWeapon++;
                if (killsWithOldWeapon >= 100) Main.NewText("кость растет");
                    
            }
        }
        
        // Если оружие использует не Item, а Projectile (например, магическое/дальнобойное)
        // public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        //{
            //if (target.life <= 0 && proj.type == ModContent.ProjectileType<YourOldWeaponProjectile>())
            //{
                //killsWithOldWeapon++;
            //}
        //}

        public override void SaveData(TagCompound tag)
        {
            tag["killsWithOldWeapon"] = killsWithOldWeapon;
        }

        public override void LoadData(TagCompound tag)
        {
            killsWithOldWeapon = tag.GetInt("killsWithOldWeapon");
        }
    }
}