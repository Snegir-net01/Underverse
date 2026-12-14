using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Utilities; // Добавляем для Utils
using Terraria.UI.Chat;
using Underverse.Content;
using System;

namespace Underverse.Content.Global
{
    public static class CustomHealthBarRenderer
    {
        

        public static void Draw(Vector2 screenPos, NPC npc, int visualHp, int karmaBar, int maxHealth, int karmaValue, bool karmaPhaseActive)
        {
            Vector2 position = npc.Center - screenPos + new Vector2(0, npc.height / 2 + 20);
            float totalWidth = MathHelper.Clamp(npc.width, 80, 200);
            float height = 12f;
            float startX = position.X - totalWidth / 2;

            // Черный фон
            Rectangle bgRect = new Rectangle((int)(startX - 2), (int)(position.Y - 2), (int)totalWidth + 4, (int)height + 4);
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, bgRect, Color.Black);

            // Красная полоса
            Rectangle redRect = new Rectangle((int)startX, (int)position.Y, (int)totalWidth, (int)height);
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, redRect, Color.Red);

            // Фиолетовая полоса (карма) надо сдвинуть на 10 процентов в право или на сколько там 
            float karmaRatio = MathHelper.Clamp( (float)karmaBar / maxHealth , 0f, 1f);
            float karmaWidth = totalWidth * karmaRatio;
            Rectangle purpleRect = new Rectangle((int)startX, (int)position.Y, (int)karmaWidth, (int)height);
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, purpleRect, new Color(170, 0, 255));

            // Желтая полоса (визуальное HP)
            float healthRatio = MathHelper.Clamp((float)visualHp / maxHealth, 0f, 1f);
            float healthWidth = totalWidth * healthRatio;
            Rectangle yellowRect = new Rectangle((int)startX, (int)position.Y, (int)healthWidth, (int)height);
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, yellowRect, Color.Yellow);
            //Я просто проверяю работу гитхаба опять опять тестирую
            if (DebugState.Enabled)
            {
                // 7. Отладочная информация (всегда поверх)
                string debugText = $"HP: {npc.life}/{maxHealth}({npc.lifeMax}) |VisualHP: {visualHp}| KarmaBar: {karmaBar} | KarmaVal: {karmaValue}";

                Vector2 textSize = FontAssets.ItemStack.Value.MeasureString(debugText);
                Vector2 textPos = position - new Vector2(textSize.X / 2, height + 20);

                // Фон для текста
                Rectangle textBg = new Rectangle((int)(textPos.X - 5), (int)(textPos.Y - 2), (int)textSize.X + 10, (int)textSize.Y + 4);
                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, textBg, Color.Black * 0.7f);

                // Сам текст
                ChatManager.DrawColorCodedStringWithShadow(
                    Main.spriteBatch,
                    FontAssets.ItemStack.Value,
                    debugText,
                    textPos,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    Vector2.One
                );
            }
        }
    }
}