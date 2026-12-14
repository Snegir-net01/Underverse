using Terraria;
using Terraria.ModLoader;

namespace Underverse.Content.Global
{
    public class KarmaGlobalItem : GlobalItem
    {
        public bool HasKarma;
        public override bool InstancePerEntity => true;
    }
}