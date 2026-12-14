using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Underverse.Content.Global;

namespace Underverse.Projectiles
{
    public class KarmaBulletProj : ModProjectile
    {
        public override string Texture => "Underverse/Assets/KarmaBulletProj";
        // Используем твой спрайт в папке Projectiles

        public override void SetStaticDefaults()
        {
            
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = 0;          // полностью своё поведение
            Projectile.extraUpdates = 1;

            // Свои хитбоксы (не обязаны совпадать со спрайтом)
            Projectile.width = 4;
            Projectile.height = 12;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 0;

            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.alpha = 0;
            Projectile.hide = false;

            if (Projectile.TryGetGlobalProjectile<KarmaGlobalProjectile>(out var kgp))
                kgp.HasKarma = true;
            if (Projectile.TryGetGlobalProjectile<IgnoreIFramesGlobalProjectile>(out var igp))
                igp.IgnoresIFrames = true;
            Projectile.GetGlobalProjectile<KarmaGlobalProjectile>().HasKarma = true;
            Projectile.GetGlobalProjectile<IgnoreIFramesGlobalProjectile>().IgnoresIFrames = true;
        }

        public override void AI()
        {
            Projectile.velocity *= 1f;
            // Если спрайт рисован "стоя" (вдоль Y), оставляем +PiOver2
            // Если "лёжа" (вдоль X), убери +MathHelper.PiOver2
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Lighting.AddLight(Projectile.Center, 0.30f, 0.10f, 0.40f);
        }

        // Точный хитбокс: пуля как линия вдоль траектории
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float collisionPoint = 0f;
            // Длина линии = текущая скорость * 2 для "вытянутого" хитбокса
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center,
                Projectile.Center + Projectile.velocity * 4f,
                Projectile.width, ref collisionPoint);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableCrit();
            modifiers.FinalDamage.Base = 0f;
            modifiers.FinalDamage.Flat = 1f;
            modifiers.SetMaxDamage(1);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.netMode != NetmodeID.Server)
            {
                SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
                for (int i = 0; i < 3; i++)
                    Dust.NewDust(target.position, target.width, target.height, DustID.PurpleTorch);
            }
        }

        

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.Kill();
            return false;
        }
    }
}
