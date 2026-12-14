using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Underverse.Content.Global
{
    public class KarmaGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        // ==============================
        // SERVER STATE (authoritative)
        // ==============================
        int realHp;
        int visualHp;
        int karmaBar;
        int karmaValue;

        bool karmaPhase;
        bool initialized;

        int drainTimer;
        const int KarmaTick = 60;

        List<int> damageQueue = new();

        int lastLife;

        // ==============================
        // UTILS
        // ==============================
        bool IsServer => Main.netMode != NetmodeID.MultiplayerClient;
        bool IsClient => Main.netMode == NetmodeID.MultiplayerClient;

        int Floor3Percent(NPC npc) => Math.Max(1, npc.lifeMax * 3 / 100);

        bool IsExcluded(NPC npc) =>
            npc.friendly || npc.townNPC || npc.CountsAsACritter;

        // ==============================
        // INIT
        // ==============================
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (IsExcluded(npc)) return;

            realHp = npc.life;
            visualHp = npc.life ;
            karmaBar = npc.lifeMax;
            karmaValue = 0;
            karmaPhase = false;
            damageQueue.Clear();
            drainTimer = 0;
            lastLife = npc.life;
            initialized = true;

            if (IsServer)
                npc.netUpdate = true;
        }

        // ==============================
        // NETWORK SYNC
        // ==============================
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter w)
        {
            w.Write(realHp);
            w.Write(visualHp);
            w.Write(karmaBar);
            w.Write(karmaValue);
            w.Write(karmaPhase);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader r)
        {
            realHp = r.ReadInt32();
            visualHp = r.ReadInt32();
            karmaBar = r.ReadInt32();
            karmaValue = r.ReadInt32();
            karmaPhase = r.ReadBoolean();

            npc.life = realHp;
        }
        // ==============================
        // EXTERNAL DAMAGE API (SERVER)
        // ==============================
        public void ApplyDirectKarmaDamage(NPC npc, int damage, int player = -1)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient) return;
            if (!initialized || IsExcluded(npc) || damage <= 0) return;

            npc.lastInteraction = player;

            realHp -= damage;
            if (realHp < 0) realHp = 0;
            npc.life = realHp;

            karmaValue += damage;
            damageQueue.Add(damage);
            karmaBar -= damage;
            visualHp -= damage * 2;

            if (!karmaPhase && visualHp <= Floor3Percent(npc)) //
            {
                karmaPhase = true;
                visualHp = Floor3Percent(npc);
            }

            
            Normalize(npc);
            npc.netUpdate = true;

            if (realHp <= 0)
                npc.checkDead();
        }

        // ==============================
        // DAMAGE INPUT (SERVER ONLY)
        // ==============================
        public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            if (!initialized)
            {
                realHp = npc.life;
                visualHp = npc.life;
                karmaBar = npc.lifeMax;
                karmaValue = 0;
                karmaPhase = false;
                initialized = true;
            }

            if (!IsServer || IsExcluded(npc)) return;
            ApplyDamage(npc, damageDone, isKarma: item.GetGlobalItem<KarmaGlobalItem>()?.HasKarma ?? false, player.whoAmI);
        }

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (!initialized)
            {
                realHp = npc.life;
                visualHp = npc.life;
                karmaBar = npc.lifeMax;
                karmaValue = 0;
                karmaPhase = false;
                initialized = true;
            }

            if (!IsServer || IsExcluded(npc)) return;

            bool karma =
                projectile.GetGlobalProjectile<KarmaGlobalProjectile>()?.HasKarma == true ||
                (projectile.owner >= 0 && projectile.owner < Main.maxPlayers &&
                 Main.player[projectile.owner].HeldItem.GetGlobalItem<KarmaGlobalItem>()?.HasKarma == true);

            ApplyDamage(npc, damageDone, karma, projectile.owner);
        }

        void ApplyDamage(NPC npc, int dmg, bool isKarma, int player)
        {
            npc.lastInteraction = player;

            realHp -= dmg;
            if (realHp < 0) realHp = 0;
            npc.life = realHp;

            if (!isKarma)
            {
                visualHp -= dmg;
                karmaBar -= dmg;
            }
            else
            {
                karmaValue += dmg;
                damageQueue.Add(dmg);
                karmaBar -= dmg;
                visualHp -= dmg * 2;

                if (!karmaPhase && visualHp <= Floor3Percent(npc))
                {
                    karmaPhase = true;
                    visualHp = Floor3Percent(npc);
                }
            }

            Normalize(npc);
            npc.netUpdate = true;

            if (realHp <= 0)
                npc.checkDead();
        }

        // ==============================
        // SERVER TICK
        // ==============================
        public override void PostAI(NPC npc)
        {
            if (!initialized)
            {
                realHp = npc.life;
                visualHp = npc.life;
                karmaBar = npc.lifeMax;
                karmaValue = 0;
                karmaPhase = false;
                initialized = true;
            }
 
            if (!IsServer || IsExcluded(npc)) return;

            drainTimer++;
            if (drainTimer < KarmaTick) return;
            drainTimer = 0;

            if (damageQueue.Count > 0)
            {
                int dmg = damageQueue[0];
                damageQueue.RemoveAt(0);

                if (realHp - dmg <= 1)
                {
                    realHp = 1;
                    karmaPhase = false;
                    damageQueue.Clear();
                    karmaValue = 0;
                    karmaBar = 0;
                }
                else
                {
                    realHp -= dmg;
                    karmaValue -= dmg;
                    karmaBar -= dmg;
                }
               
                npc.life = realHp;

                

                Normalize(npc);
                npc.netUpdate = true;
            }

            lastLife = npc.life;
        }

        // ==============================
        // NORMALIZATION
        // ==============================
        void Normalize(NPC npc)
        {
            int floor = Floor3Percent(npc);

            realHp = Math.Clamp(realHp, 0, npc.lifeMax);
            karmaBar = Math.Clamp(karmaBar , 0, npc.lifeMax);
            karmaValue = Math.Clamp(karmaValue, 0, npc.lifeMax * 2);

            if (karmaPhase)
                visualHp = floor;
            else
                visualHp = Math.Clamp(visualHp, floor, npc.lifeMax);
        }

        // ==============================
        // CLIENT VISUALS
        // ==============================

        public override void SetDefaults(NPC npc)
        {
            if (IsExcluded(npc))
                return;

            if (!initialized)
            {
                realHp = npc.life;
                visualHp = npc.life;
                karmaBar = npc.lifeMax;
                karmaValue = 0;
                karmaPhase = false;
                initialized = true;
            }
            // клиентская инициализация-заглушка
            if (Main.netMode == NetmodeID.MultiplayerClient && !initialized)
            {
                realHp = npc.life;
                visualHp = npc.life;
                karmaBar = npc.lifeMax;
                karmaValue = 0;
                karmaPhase = false;
                initialized = true;

            }
        }

        public override bool? DrawHealthBar(NPC npc, byte hbPosition, ref float scale, ref Vector2 position)
        {
            if (Main.netMode == NetmodeID.Server)
                return null;

            if (IsExcluded(npc))
                return null;

            // отключаем ТОЛЬКО ванильный бар
            return false;
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Main.netMode == NetmodeID.Server) return;
            
            if (IsExcluded(npc)) return;

            int drawVisualHp = initialized ? visualHp : npc.life;
            int drawKarmaBar = initialized ? karmaBar : npc.life;
            int drawKarmaValue = initialized ? karmaValue : 0;
            bool drawPhase = initialized && karmaPhase;

            CustomHealthBarRenderer.Draw(
                screenPos,
                npc,
                visualHp,
                karmaBar,
                npc.lifeMax,
                karmaValue,
                karmaPhase
            );
        }
    }
}
