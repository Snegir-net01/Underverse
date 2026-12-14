using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Underverse.Content.Global
{
    public class KarmaGlobalProjectile : GlobalProjectile
    {
        public bool HasKarma { get; set; }
        public override bool InstancePerEntity => true;
        public override void SetDefaults(Projectile projectile)
        {
            if (projectile.TryGetGlobalProjectile(out KarmaGlobalProjectile karmaProj))
            {
                karmaProj.HasKarma = HasKarma;
            }
        }
    }

}
