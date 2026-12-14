using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework.Input;
using Underverse.Content;

namespace Underverse
{
    public class UnderverseInputSystem : ModSystem
    {
        private static bool wasF7Pressed = false;

        public override void PostUpdateInput()
        {
            if (Main.dedServ) return;

            // Проверяем состояние F7
            bool isF7Down = Main.keyState.IsKeyDown(Keys.F7);

            if (isF7Down && !wasF7Pressed)
            {
                DebugState.Enabled = !DebugState.Enabled;
                Main.NewText($"[Underverse] Debug overlay: {(DebugState.Enabled ? "ON" : "OFF")}", 150, 255, 150);
            }

            wasF7Pressed = isF7Down;
        }
    }
}
