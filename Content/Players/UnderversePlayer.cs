using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Underverse.Content.Players
{
    public class UnderversePlayer : ModPlayer
    {

        public int AttackState = 0;

        // Список активных статичных проекций
        public List<int> ActiveBlasters = new List<int>();

        // Максимальное количество проекций
        public const int MaxBlasters = 3;

        // Позиция курсора в момент отпускания
        public Vector2 ReleaseDirection = Vector2.Zero;

        // Сброс состояния при смене оружия
        public override void ResetEffects()
        {
            if (Player.HeldItem.type != ModContent.ItemType<Items.SmallGasterBlaster_Magic>())
            {
                AttackState = 0;
                ActiveBlasters.Clear();
            }
        }
    }
}
