using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.DataStructures;
using System.IO;
using Terraria.ModLoader.IO;
using System.Collections.Generic;
using Terraria.DataStructures;

namespace Underverse.Content.Global
{
    public class IgnoreIFramesGlobalNPC : GlobalNPC
    {
        public static Rectangle GetWeaponHitbox(Player player)
        {
            Item item = player.HeldItem;
            if (item == null || item.IsAir)
                return Rectangle.Empty;

            Vector2 center = player.MountedCenter;
            float rotation = player.itemRotation;
            Vector2 direction = rotation.ToRotationVector2() * player.direction;
            float reach = item.Size.Length();
            Vector2 tip = center + direction * reach;
            Vector2 size = new Vector2(item.width, item.height);

            return new Rectangle(
                (int)(tip.X - size.X / 2),
                (int)(tip.Y - size.Y / 2),
                (int)size.X,
                (int)size.Y
            );
        }

        public override void PostAI(NPC npc)
        {
            if (!npc.active || npc.friendly || npc.townNPC || npc.dontTakeDamage)
                return;

            foreach (Player player in Main.player)
            {
                if (!player.active || player.dead)
                    continue;

                Item held = player.HeldItem;
                if (held == null || held.IsAir)
                    continue;

                var ignoreGlobal = held.GetGlobalItem<IgnoreIFramesGlobalItem>();
                if (ignoreGlobal == null || !ignoreGlobal.IgnoresIFrames)
                    continue;

                // Только если игрок атакует
                if (player.itemAnimation <= 0 || player.itemTime <= 0)
                    continue;

                // Только ближний бой и не "noMelee"
                if (held.noMelee)
                    continue;

                // Только если NPC рядом
                if (Vector2.Distance(player.Center, npc.Center) > 160f)
                    continue;

                Rectangle itemHitbox = GetWeaponHitbox(player);
                Rectangle npcHitbox = npc.getRect();

                if (itemHitbox.Intersects(npcHitbox))
                {
                    

                    int dmg = player.GetWeaponDamage(held);

                    var info = new NPC.HitInfo()
                    {
                        Damage = dmg,
                        Knockback = held.knockBack,
                        HitDirection = player.direction,
                        Crit = Main.rand.Next(100) < player.GetWeaponCrit(held)
                    };

                    // Получаем доступ к механике кармы
                    if (npc.TryGetGlobalNPC(out KarmaGlobalNPC karma))
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            karma.ApplyDirectKarmaDamage(npc, dmg, player.whoAmI);
                        }

                        // клиентские визуалы
                        if (Main.netMode != NetmodeID.Server)
                        {
                            CombatText.NewText(npc.Hitbox, new Color(255, 160, 20), dmg, dramatic: false, dot: true);
                        }

                        npc.justHit = true;
                    }

                }
            }
        }

        public override bool InstancePerEntity => true;
    }
}
