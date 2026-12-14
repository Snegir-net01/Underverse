using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Underverse.Content.Global; // твои глобалы

namespace Underverse.Projectiles
{
    public class DustKarmaBulletProj : ModProjectile
    {
        public override string Texture => "Underverse/Assets/DustKarmaBulletProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = 0;
            Projectile.extraUpdates = 1;

            Projectile.width = 4;
            Projectile.height = 15;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 0;

            // 666 секунд жизни
            Projectile.timeLeft = 666;

            Projectile.ignoreWater = true;
            Projectile.tileCollide = false; // стартуем во "висении": коллизии выключены
            Projectile.alpha = 0;
            Projectile.hide = false;

            // Глобальные флаги (карма обрабатывается в KarmaGlobalNPC.OnHitByProjectile)
            Projectile.GetGlobalProjectile<KarmaGlobalProjectile>().HasKarma = true;
            Projectile.GetGlobalProjectile<IgnoreIFramesGlobalProjectile>().IgnoresIFrames = true;
        }

        public override void AI()
        {
            // ===== состояние "застряла в тайле" =====
            if (Projectile.ai[0] == 2f)
            {
                if (Projectile.localAI[0] > 0f)
                {
                    Projectile.localAI[0]--;
                    Projectile.velocity = Vector2.Zero; // стоим колом
                    return;
                }
                else
                {
                    // По истечении 66 тиков продолжаем полёт
                    Projectile.ai[0] = 1f;
                    Projectile.tileCollide = true;
                    Projectile.netUpdate = true;
                }
            }

            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            // ----------------- параметры -----------------
            const float desiredPerTickSlow = 0.89f;   // желаемое замедление ЗА ТИК
            const float stopSpeedThreshold = 0.05f;
            const float searchRange = 2000f;
            const float launchSpeed = 16f;
            const float maxSpreadDegrees = 18f;
            // --------------------------------------------

            // учёт extraUpdates — чтобы за "игровой тик" итог был 0.89
            float perUpdateSlow = MathF.Pow(desiredPerTickSlow, 1f / (Projectile.extraUpdates + 1));

            // одноразовая инициализация индивидуального разброса
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = 1f;
                float frac = (float)((Projectile.whoAmI * 0.6180339887498948) % 1.0);
                Projectile.localAI[1] = (frac - 0.5f) * MathHelper.ToRadians(maxSpreadDegrees);
                Projectile.netUpdate = true;
            }
            float myAngleOffset = Projectile.localAI[1];

            // Владелец держит кнопку?
            bool ownerHolding = false;
            if (Projectile.owner == Main.myPlayer)
                ownerHolding = player.channel || player.controlUseItem;

            // ===== фаза "висения/накопления" при зажатой ЛКМ =====
            if (Projectile.ai[0] == 0f)
            {
                Projectile.tileCollide = true; // В ЭТОЙ ФАЗЕ НЕ СТАЛКИВАЕМСЯ
                Projectile.velocity *= perUpdateSlow;

                if (Projectile.velocity.LengthSquared() < stopSpeedThreshold * stopSpeedThreshold)
                    Projectile.velocity = Vector2.Zero;

                if (Projectile.velocity.LengthSquared() > 0.0001f)
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

                Lighting.AddLight(Projectile.Center, 0.30f, 0.10f, 0.40f);

                // Отпустили ЛКМ → выпускаем
                if (Projectile.owner == Main.myPlayer && !ownerHolding)
                {
                    Projectile.ai[0] = 1f;
                    Projectile.tileCollide = true; // теперь можем сталкиваться и застревать
                    Projectile.netUpdate = true;

                    // Поиск цели (приоритет боссы)
                    NPC target = null;
                    float bestDistSq = searchRange * searchRange;

                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC npc = Main.npc[i];
                        if (npc.CanBeChasedBy() && npc.active && !npc.friendly && npc.boss)
                        {
                            float d2 = Vector2.DistanceSquared(Projectile.Center, npc.Center);
                            if (d2 < bestDistSq) { bestDistSq = d2; target = npc; }
                        }
                    }
                    if (target == null)
                    {
                        bestDistSq = searchRange * searchRange;
                        for (int i = 0; i < Main.maxNPCs; i++)
                        {
                            NPC npc = Main.npc[i];
                            if (npc.CanBeChasedBy() && npc.active && !npc.friendly)
                            {
                                float d2 = Vector2.DistanceSquared(Projectile.Center, npc.Center);
                                if (d2 < bestDistSq) { bestDistSq = d2; target = npc; }
                            }
                        }
                    }

                    Vector2 dir = target != null
                        ? (target.Center - Projectile.Center)
                        : (Main.MouseWorld - Projectile.Center);

                    if (dir.LengthSquared() < 0.0001f)
                        dir = Vector2.UnitX * player.direction;

                    dir.Normalize();
                    dir = dir.RotatedBy(myAngleOffset);   // индивидуальный разброс пули
                    Projectile.velocity = dir * launchSpeed;

                    SoundEngine.PlaySound(SoundID.Item11, Projectile.position);
                    return;
                }

                // Ничего не делаем дальше в этой фазе
                return;
            }

            // ===== фаза "полёт" ===== (ai[0] == 1)
            if (Projectile.velocity.LengthSquared() > 0.0001f)
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Lighting.AddLight(Projectile.Center, 0.30f, 0.10f, 0.40f);
        }

        // Хитбокс как "линия" по траектории
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center,
                Projectile.Center + Projectile.velocity * 4f,
                Projectile.width, ref collisionPoint);
        }

        // Урон фиксируем на 6, криты запрещаем
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableCrit();
            modifiers.FinalDamage.Base = 0f;
            modifiers.FinalDamage.Flat = 6f;
            modifiers.SetMaxDamage(6);
        }

        // НИЧЕГО НЕ ДЕЛАЕМ с кармой здесь — её применит KarmaGlobalNPC.OnHitByProjectile
        // public override void OnHitNPC(...) { }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // Застреваем ТОЛЬКО в фазе полёта
            if (Projectile.ai[0] == 1f)
            {
                Projectile.ai[0] = 2f;        // STUCK
                Projectile.localAI[0] = 66f;  // таймер застревания
                Projectile.velocity = Vector2.Zero;
                Projectile.position = Projectile.oldPosition; // подстраховка — не пролезть в тайл
                Projectile.tileCollide = false;               // пока застряла — коллизии off
                Projectile.netUpdate = true;
                return false; // не убиваем снаряд, отменяем ванильную обработку
            }

            // Висение (ai[0]==0) не должно коллидить вообще (tileCollide=false), но на всякий случай:
            return true;
        }

    }
}
