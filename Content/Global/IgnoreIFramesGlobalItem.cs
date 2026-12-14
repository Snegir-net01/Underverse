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

namespace Underverse.Content.Global
{
    public class IgnoreIFramesGlobalItem : GlobalItem
    {
        public bool IgnoresIFrames = false;

        public override bool InstancePerEntity => true;
        

    }
}
