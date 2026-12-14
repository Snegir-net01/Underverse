using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Underverse.Content.Global;
using Underverse.Projectiles;

namespace Underverse
{

    public class Underverse : Mod
    {

        public enum MessageType : byte
        {
            SyncKarmaData
        }
        
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            try
            {
                MessageType msgType = (MessageType)reader.ReadByte();
                /*
                switch (msgType)
                {
                    case MessageType.SyncKarmaData:
                        int npcWhoAmI = reader.ReadInt32();
                        if (npcWhoAmI < 0 || npcWhoAmI >= Main.npc.Length)
                            return;

                        NPC npc = Main.npc[npcWhoAmI];

                        if (!npc.active || npc.lifeMax <= 0)
                            return;

                        if (npc.TryGetGlobalNPC(out KarmaGlobalNPC karmaNPC))
                        {
                            // ��������� ������ � ��� �� �������, ��� � SendKarmaSync
                            karmaNPC.realHp = Math.Clamp(reader.ReadInt32(), 0, npc.lifeMax);
                            karmaNPC.visualHp = reader.ReadInt32();
                            karmaNPC.karmaBar = reader.ReadInt32();
                            karmaNPC.karmaValue = reader.ReadInt32();
                            karmaNPC.karmaPhaseActive = reader.ReadBoolean();
                            karmaNPC.visualHpFlag = reader.ReadBoolean();

                            // ������� �����
                            karmaNPC.QueueDMG.Clear();
                            int queueCount = reader.ReadInt32();

                            // ������������ �� �����
                            for (int i = 0; i < queueCount && reader.BaseStream.Position + 4 <= reader.BaseStream.Length; i++)
                            {
                                karmaNPC.QueueDMG.Add(reader.ReadInt32());
                            }

                            npc.life = Math.Clamp(karmaNPC.realHp, 0, npc.lifeMax); // ���������� ���������� �����
                            npc.netUpdate = true;
                        }
                        break;
                }
                */
            }
            catch (Exception ex)
            {
                Logger.Error($"[Underverse] Error handling packet: {ex}");
            }
        }



    }

}
