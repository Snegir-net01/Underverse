
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Underverse.Content.Global;
using Underverse.Content.Players;
using Underverse.Content;
using System;

namespace Underverse.Projectiles
{
    public class GasterBlasterProjectile : ModProjectile
    {


        public override string Texture => "Underverse/Assets/GasterBlasterProjectile";


        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3600; // 1 минута
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
        }



        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            // Слежение за нажатием
            if (Projectile.ai[1] == 0)
            {

                if (!Main.mouseLeft)
                {
                    int offsetX = (int)Projectile.ai[0];
                    int offsetY = (int)Projectile.ai[2];
                    Vector2 target = owner.Center + new Vector2(offsetX * owner.direction, offsetY);
                    Projectile.Center = target;

                   
                    Projectile.velocity = Vector2.Zero; // сброс скорости

                    Vector2 dir = Main.MouseWorld - Projectile.Center;
                    if (dir != Vector2.Zero)
                        Projectile.rotation = dir.ToRotation();

                    //Projectile.ai[3] = Main.MouseWorld.X < Projectile.Center.X ? 1f : 0f;

                    Projectile.ai[1] = 1;
                    Projectile.localAI[0] = 0;
                    Projectile.frame = 1;
                    // === СПАВН ЛАЗЕРА ТЕСТОВЫЙ ===
                    if (Main.myPlayer == Projectile.owner)
                    {
                        int laserIndex = Projectile.NewProjectile(
                            Projectile.GetSource_FromThis(),
                            Projectile.Center,
                            Vector2.Zero,
                            ModContent.ProjectileType<GasterLaser>(),
                            Projectile.damage,
                            Projectile.knockBack,
                            Projectile.owner,
                            Projectile.whoAmI // передаём индекс бластера в ai[0]
                        );

                        Main.NewText("Laser spawned: " + laserIndex); // ⚡ Отладка в чат
                    }



                }
                else
                {
                    // обычное следование за спиной
                    int offsetX = (int)Projectile.ai[0];
                    int offsetY = (int)Projectile.ai[2];
                    Vector2 target = owner.Center + new Vector2(offsetX * owner.direction, offsetY);
                    Projectile.Center = Vector2.Lerp(Projectile.Center, target, 0.25f);

                    Vector2 dir = Main.MouseWorld - Projectile.Center;
                    if (dir != Vector2.Zero)
                        Projectile.rotation = dir.ToRotation();

                    Projectile.frame = 0;
                }
            }
            else if (Projectile.ai[1] == 1)
            {
                float recoilForce = 2.5f;
                float pulse = (float)Math.Sin(Projectile.localAI[0] / 60f * MathHelper.Pi);

                Vector2 recoilDir = -Projectile.rotation.ToRotationVector2();
                if (DebugState.Enabled) // если ты используешь свой флаг отладки
                {
                    Vector2 recoilDir1 = -Projectile.rotation.ToRotationVector2();
                    Dust.NewDustPerfect(Projectile.Center, DustID.Electric, recoilDir1 * 5f, 150, Color.Red, 1f);

                }
                Projectile.Center += recoilDir * recoilForce * pulse;

                Projectile.localAI[0]++;
                if (Projectile.localAI[0] >= 60)
                {
                    Projectile.ai[1] = 2;
                    Projectile.localAI[0] = 0;
                    Projectile.frame = 2;
                    
                }

            }
            else if (Projectile.ai[1] == 2)
            {
                Projectile.localAI[0]++;
                if (Projectile.localAI[0] >= 60)
                {
                    Projectile.Kill();
                }
            }
        }

        public override void PostDraw(Color lightColor)
        {
            if (DebugState.Enabled) Utils.DrawBorderString(Main.spriteBatch, "Frame: " + Projectile.frame, Projectile.Center - Main.screenPosition + new Vector2(0, -60), Color.White);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

            // Размер одного кадра
            int frameHeight = texture.Height / Main.projFrames[Projectile.type];
            Rectangle sourceRectangle = new Rectangle(
                0,
                Projectile.frame * frameHeight,
                texture.Width,
                frameHeight
            );

            Vector2 origin = new Vector2(texture.Width / 2f, frameHeight / 2f);

            SpriteEffects effects = SpriteEffects.None;
            if (Projectile.rotation > MathHelper.PiOver2 || Projectile.rotation < -MathHelper.PiOver2)
            {
                effects = SpriteEffects.FlipVertically;
            }

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                sourceRectangle,
                lightColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                effects,
                0
            );

            return false; // отключаем стандартную отрисовку
        }




    }
}
