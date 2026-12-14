using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Underverse.Content.Global;


namespace Underverse.Projectiles
{
    public class GasterLaser : ModProjectile
    {
        public override string Texture => "Underverse/Assets/GasterLaser";

        

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36; 
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.hide = false; // Скрываем стандартный спрайт
            Projectile.GetGlobalProjectile<KarmaGlobalProjectile>().HasKarma = true;
            Projectile.GetGlobalProjectile<IgnoreIFramesGlobalProjectile>().IgnoresIFrames = true;

        }
        public override void AI()
        {
            int blasterIndex = (int)Projectile.ai[0];
            if (blasterIndex < 0 || blasterIndex >= Main.maxProjectiles)
            {
                Projectile.Kill();
                return;
            }

            Projectile blaster = Main.projectile[blasterIndex];
            if (!blaster.active || blaster.type != ModContent.ProjectileType<GasterBlasterProjectile>())
            {
                Projectile.Kill();
                return;
            }

            // Лазер живёт только пока бластер в фазе 1 или 2
            if (blaster.ai[1] < 1 || blaster.ai[1] > 2)
            {
                Projectile.Kill();
                return;
            }

            // === Позиция старта ===
            Vector2 direction = blaster.rotation.ToRotationVector2();
            Vector2 startOffset = new Vector2(40f, 0f);
            if (direction.X < 0) startOffset.X = -40f;
            Vector2 start = blaster.Center + startOffset;

            // === Проверка длины до стены ===
            float maxLength = 2000f;
            Vector2 end = start + direction * maxLength;
            for (float i = 0; i < maxLength; i += 4f)
            {
                Vector2 checkPos = start + direction * i;
                if (!Collision.CanHitLine(start, 1, 1, checkPos, 1, 1))
                {
                    end = checkPos;
                    break;
                }
            }

            Projectile.Center = start;
            Projectile.velocity = direction;
            Projectile.rotation = blaster.rotation;

            Projectile.localAI[0] = Vector2.Distance(start, end);

            // === Урон каждую тик ===
            Projectile.damage = blaster.damage;
            Projectile.position = start;
            Projectile.width = (int)Projectile.localAI[0];
            Projectile.height = 8; // толщина лазера хитбокс
        }


        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>("Underverse/Assets/GasterLaser").Value;
            Vector2 origin = new Vector2(texture.Width / 2f, 0f);

            for (float i = 0; i <= Projectile.localAI[0]; i += texture.Height)
            {
                Vector2 drawPos = Projectile.Center + Projectile.velocity * i - Main.screenPosition;
                Main.EntitySpriteDraw(texture, drawPos, null, Color.White, Projectile.rotation, origin, 1f, SpriteEffects.None, 0);
            }

            return false;
        }


    }
}
