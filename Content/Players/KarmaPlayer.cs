using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using System.IO;

namespace Underverse.Content.Players
{
    public class KarmaPlayer : ModPlayer
    {
        public int CurrentKarma;

        public void AddKarma(int amount)
        {
            CurrentKarma += amount;
            if (CurrentKarma < 0) CurrentKarma = 0;

            if (Main.netMode == NetmodeID.Server)
                Sync();
        }

        public void Sync()
        {
            if (Main.netMode == NetmodeID.SinglePlayer) return;

            ModPacket p = Mod.GetPacket();
            p.Write((byte)MyPacketID.SyncKarma);
            p.Write((byte)Player.whoAmI);
            p.Write(CurrentKarma);
            p.Send();
        }
    }

    public enum MyPacketID : byte
    {
        RequestAddKarma,
        SyncKarma
    }
}
