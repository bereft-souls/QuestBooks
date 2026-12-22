using QuestBooks.Assets;
using ReLogic.Graphics;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Terraria.GameContent;
using Terraria.UI.Chat;

namespace QuestBooks.Utilities
{
    public enum TextAlignment
    {
        Left,
        Middle,
        Right
    }

    public static partial class Utils
    {
        private static readonly FieldInfo blendStateField = typeof(SpriteBatch).GetField("blendState", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo samplerStateField = typeof(SpriteBatch).GetField("samplerState", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo depthStencilStateField = typeof(SpriteBatch).GetField("depthStencilState", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo rasterizerStateField = typeof(SpriteBatch).GetField("rasterizerState", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo customEffectField = typeof(SpriteBatch).GetField("customEffect", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo transformMatrixField = typeof(SpriteBatch).GetField("transformMatrix", BindingFlags.Instance | BindingFlags.NonPublic);

        public static void GetDrawParameters(this SpriteBatch spriteBatch,
            out BlendState blendState,
            out SamplerState samplerState,
            out DepthStencilState depthStencilState,
            out RasterizerState rasterizerState,
            out Effect effect,
            out Matrix matrix)
        {
            blendState = (BlendState)blendStateField.GetValue(spriteBatch);
            samplerState = (SamplerState)samplerStateField.GetValue(spriteBatch);
            depthStencilState = (DepthStencilState)depthStencilStateField.GetValue(spriteBatch);
            rasterizerState = (RasterizerState)rasterizerStateField.GetValue(spriteBatch);
            effect = customEffectField.GetValue(spriteBatch) as Effect; // can be null
            matrix = (Matrix)transformMatrixField.GetValue(spriteBatch);
        }

        public static void DrawRectangle(this SpriteBatch spriteBatch, Rectangle rectangle, Color color, float stroke = 2f, bool fill = false)
        {
            Texture2D pixel = QuestAssets.MagicPixel;

            if (fill)
            {
                spriteBatch.Draw(pixel, rectangle, color);
                return;
            }

            int halfStroke = (int)Math.Ceiling(stroke * 0.5f);
            spriteBatch.Draw(pixel, new Rectangle(rectangle.Left - halfStroke, rectangle.Top - halfStroke, rectangle.Width + (int)stroke, (int)stroke), color);
            spriteBatch.Draw(pixel, new Rectangle(rectangle.Left - halfStroke, rectangle.Top - halfStroke, (int)stroke, rectangle.Height + (int)stroke), color);
            spriteBatch.Draw(pixel, new Rectangle(rectangle.Left - halfStroke, rectangle.Bottom - halfStroke, rectangle.Width + (int)stroke, (int)stroke), color);
            spriteBatch.Draw(pixel, new Rectangle(rectangle.Right - halfStroke, rectangle.Top - halfStroke, (int)stroke, rectangle.Height + (int)stroke), color);
        }

        /// <summary>
        /// The area covered by a progress banner drawn by <see cref="DrawProgressBanner"/> with its top-left corner at <paramref name="topLeft"/>.
        /// </summary>
        public static Rectangle ProgressBannerBounds(Vector2 topLeft, float scale)
        {
            Vector2 size = QuestAssets.ProgressBanner.Asset.Size() * scale;
            return new Rectangle((int)topLeft.X, (int)topLeft.Y, (int)size.X, (int)size.Y);
        }

        /// <summary>
        /// How many of <paramref name="quests"/> are complete, out of how many, counting each quest once.
        /// </summary>
        public static (int completed, int total) CountCompletion(IEnumerable<Quests.Quest> quests)
        {
            int total = 0, completed = 0;

            foreach (var quest in quests.Distinct())
            {
                total++;
                if (quest.Completed)
                    completed++;
            }

            return (completed, total);
        }

        /// <summary>
        /// The fraction of <paramref name="quests"/> that are complete, counting each quest once, or <c>float.NaN</c> if there are none.
        /// </summary>
        public static float CompletionRatio(IEnumerable<Quests.Quest> quests)
        {
            var (completed, total) = CountCompletion(quests);
            return total > 0 ? (float)completed / total : float.NaN;
        }

        /// <summary>
        /// The hover text for a progress banner: <c>"completed / total"</c>, in lime green once every quest is complete.
        /// </summary>
        public static string ProgressBannerTooltip(IEnumerable<Quests.Quest> quests)
        {
            var (completed, total) = CountCompletion(quests);
            string text = $"{completed} / {total}";
            return total > 0 && completed == total ? $"[c/96E664:{text}]" : text;
        }

        /// <summary>
        /// Draws a library progress banner with its top-left corner at <paramref name="topLeft"/>.<br/>
        /// While <paramref name="progress"/> is below 1, a blue banner shows it rounded down to the nearest percent.
        /// At 1 (complete), a red banner with a crown is drawn instead. Nothing is drawn when <paramref name="progress"/> is <c>float.NaN</c>.<br/>
        /// The banner textures are 2x pixel art, like the library scrolls, and are drawn at <paramref name="scale"/>.
        /// </summary>
        public static void DrawProgressBanner(this SpriteBatch spriteBatch, Vector2 topLeft, float progress, float scale)
        {
            if (float.IsNaN(progress))
                return;

            bool complete = progress >= 1f;

            spriteBatch.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, blend, SamplerState.PointClamp, depth, raster, effect, matrix);

            Texture2D banner = complete ? QuestAssets.CompletedBanner : QuestAssets.ProgressBanner;
            spriteBatch.Draw(banner, topLeft, null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            // The centre of the banner's face, below the fold at its top
            Vector2 faceCenter = topLeft + new Vector2(15f, 19f) * scale;

            if (complete)
            {
                Texture2D crown = QuestAssets.CompletedCrown;
                spriteBatch.Draw(crown, faceCenter, null, Color.White, 0f, crown.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            }

            else
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, blend, SamplerState.LinearClamp, depth, raster, effect, matrix);

                // The small offset keeps float error from dropping an exact percent (0.29f * 100 is 28.99...)
                int percent = Math.Clamp((int)Math.Floor(progress * 100.0 + 0.0001), 0, 99);
                string text = $"{percent}%";

                // Every value is sized like the widest one, so the number keeps one size as it climbs
                var font = FontAssets.DeathText.Value;
                Vector2 widest = font.MeasureString("99%");
                Vector2 textArea = new Vector2(26f, 20f) * scale;
                float textScale = Math.Min(textArea.X / widest.X, textArea.Y / widest.Y) * 1.2f;

                spriteBatch.DrawOutlinedString(font, text, faceCenter + new Vector2(0f, 2f) * scale, font.MeasureString(text) * 0.5f, textScale, 1.5f * scale, new Color(40, 48, 96), Color.White);
            }

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
        }

        public static void DrawParagraphText(this SpriteBatch spriteBatch, DynamicSpriteFont font, Vector2 position, string text, float scale, int maxWidth, float verticalSpacing, float stroke = 1.6f) =>
            DrawParagraphText(spriteBatch, font, position, text, scale, maxWidth, verticalSpacing, null, out _, stroke);

        public static void DrawParagraphText(this SpriteBatch spriteBatch, DynamicSpriteFont font, Vector2 position, string text, float scale, int maxWidth, float verticalSpacing, Vector2? mousePosition, out TextSnippet hoveredSnippet, float stroke = 1.6f)
        {
            var list = WordwrapStringSmarter(text, Color.White, font, maxWidth, -1);
            hoveredSnippet = null;

            for (int i = 0; i < list.Count; i++)
            {
                DrawColorCodedStringNoColorWave(spriteBatch,
                    font,
                    list[i].ToArray(),
                    position + new Vector2(0f, verticalSpacing * scale * i),
                    0f,
                    Vector2.Zero,
                    Vector2.One * scale,
                    mousePosition,
                    out int hoveredSnippetIndex,
                    spread: stroke);

                if (hoveredSnippetIndex >= 0)
                    hoveredSnippet = list[i][hoveredSnippetIndex];
            }
        }

        private static List<List<TextSnippet>> WordwrapStringSmarter(string text, Color c, DynamicSpriteFont font, int maxWidth, int maxLines)
        {
            TextSnippet[] array = ChatManager.ParseMessage(text, c).ToArray();
            List<List<TextSnippet>> list = new List<List<TextSnippet>>();
            List<TextSnippet> list2 = new List<TextSnippet>();
            foreach (TextSnippet textSnippet in array)
            {
                string[] array2 = textSnippet.Text.Split('\n');
                for (int j = 0; j < array2.Length - 1; j++)
                {
                    list2.Add(textSnippet.CopyMorph(array2[j]));
                    list.Add(list2);
                    list2 = new List<TextSnippet>();
                }

                list2.Add(textSnippet.CopyMorph(array2[array2.Length - 1]));
            }

            list.Add(list2);
            if (maxWidth != -1)
            {
                for (int k = 0; k < list.Count; k++)
                {
                    List<TextSnippet> list3 = list[k];
                    float num = 0f;
                    for (int l = 0; l < list3.Count; l++)
                    {
                        float stringLength = list3[l].GetStringLength(font);
                        if (stringLength + num > (float)maxWidth)
                        {
                            // Glyphs (items, NPCs) can't be split like words: each half would draw the whole glyph.
                            // One that spills over the edge is bumped to start the next line instead, unless it already starts this one.
                            if (list3[l].GetType() != typeof(TextSnippet))
                            {
                                if (l == 0)
                                {
                                    num += stringLength;
                                    continue;
                                }

                                list.Insert(k + 1, list3.Skip(l).ToList());
                                list[k] = list3.Take(l).ToList();
                                break;
                            }

                            int num2 = maxWidth - (int)num;
                            if (num > 0f)
                                num2 -= 16;

                            int num3 = Math.Min(list3[l].Text.Length, num2 / 8);

                            // Loop added by TML. Explain what this is?
                            for (int i = 0; i < list3[l].Text.Length; i++)
                            {
                                // TODO: hypen?, more efficient, binary search?, use ChatManager.GetStringSize to support other tags better.
                                if (font.MeasureString(list3[l].Text.Substring(0, i)).X * list3[l].Scale < num2)
                                    num3 = i;
                            }

                            if (num3 < 0)
                                num3 = 0;

                            string[] array3 = list3[l].Text.Split(' ');
                            int num4 = num3;
                            if (array3.Length > 1)
                            {
                                num4 = 0;
                                for (int m = 0; m < array3.Length; m++)
                                {
                                    bool flag = num4 == 0;
                                    if (!(num4 + array3[m].Length <= num3 || flag))
                                        break;

                                    num4 += array3[m].Length + 1;
                                }

                                if (num4 > num3)
                                    num4 = num3;
                            }

                            string newText = list3[l].Text.Substring(0, num4);
                            string newText2 = list3[l].Text.Substring(num4);

                            if (!string.IsNullOrWhiteSpace(newText2))
                            {
                                while (char.IsWhiteSpace(newText2[0]))
                                    newText2 = newText2[1..];
                            }

                            list2 = new List<TextSnippet>
                            {
                                list3[l].CopyMorph(newText2)
                            };

                            for (int n = l + 1; n < list3.Count; n++)
                            {
                                list2.Add(list3[n]);
                            }

                            list3[l] = list3[l].CopyMorph(newText);
                            list[k] = list[k].Take(l + 1).ToList();
                            list.Insert(k + 1, list2);
                            break;
                        }

                        num += stringLength;
                    }

                    num = 0f;
                }
            }

            if (maxLines != -1)
            {
                while (list.Count > maxLines)
                {
                    list.RemoveAt(maxLines);
                }
            }

            return list;
        }

        public static Vector2 DrawColorCodedStringNoColorWave(SpriteBatch spriteBatch, DynamicSpriteFont font, TextSnippet[] snippets, Vector2 position, float rotation, Vector2 origin, Vector2 baseScale, Vector2? mousePosition, out int hoveredSnippet, float maxWidth = -1f, float spread = 2f)
        {
            DrawColorCodedStringShadow(spriteBatch, font, snippets, position, Color.Black, rotation, origin, baseScale, maxWidth, spread);
            return DrawColorCodedString(spriteBatch, font, snippets, position, Color.White, rotation, origin, baseScale, mousePosition, out hoveredSnippet, maxWidth);//, ignoreColors: true);
        }

        public static void DrawColorCodedStringShadow(SpriteBatch spriteBatch, DynamicSpriteFont font, TextSnippet[] snippets, Vector2 position, Color baseColor, float rotation, Vector2 origin, Vector2 baseScale, float maxWidth = -1f, float spread = 2f)
        {
            for (int i = 0; i < ChatManager.ShadowDirections.Length; i++)
                DrawColorCodedString(spriteBatch, font, snippets, position + ChatManager.ShadowDirections[i] * spread, baseColor, rotation, origin, baseScale, null, out var _, maxWidth, ignoreColors: true);
        }

        public static Vector2 DrawColorCodedString(SpriteBatch spriteBatch, DynamicSpriteFont font, TextSnippet[] snippets, Vector2 position, Color baseColor, float rotation, Vector2 origin, Vector2 baseScale, Vector2? mousePosition, out int hoveredSnippet, float maxWidth, bool ignoreColors = false)
        {
            int num = -1;
            Vector2 vec = mousePosition ?? -Vector2.One;
            Vector2 vector = position;
            Vector2 result = vector;
            float x = font.MeasureString(" ").X;
            Color color = baseColor;
            float num2 = 1f;
            float num3 = 0f;
            for (int i = 0; i < snippets.Length; i++)
            {
                TextSnippet textSnippet = snippets[i];
                textSnippet.Update();
                if (!ignoreColors)
                    color = textSnippet.Color;

                num2 = textSnippet.Scale;

                if (textSnippet.GetType() != typeof(TextSnippet))
                    num2 /= baseScale.X;

                /*
                if (textSnippet.UniqueDraw(justCheckingString: false, out var size, spriteBatch, vector, color, num2)) {
                */
                if (textSnippet.UniqueDraw(justCheckingString: false, out Vector2 size, spriteBatch, vector, color, baseScale.X * num2))
                {
                    if (vec.Between(vector, vector + size))
                        num = i;

                    /*
                    vector.X += size.X * baseScale.X * num2;
                    */
                    vector.X += size.X;

                    result.X = Math.Max(result.X, vector.X);
                    continue;
                }

                string[] array = textSnippet.Text.Split('\n');
                array = Regex.Split(textSnippet.Text, "(\n)");
                bool flag = true;
                foreach (string text in array)
                {
                    string[] array2 = Regex.Split(text, "( )");
                    array2 = text.Split(' ');
                    if (text == "\n")
                    {
                        vector.Y += (float)font.LineSpacing * num3 * baseScale.Y;
                        vector.X = position.X;
                        result.Y = Math.Max(result.Y, vector.Y);
                        num3 = 0f;
                        flag = false;
                        continue;
                    }

                    for (int k = 0; k < array2.Length; k++)
                    {
                        if (k != 0)
                            vector.X += x * baseScale.X * num2;

                        if (maxWidth > 0f)
                        {
                            float num4 = font.MeasureString(array2[k]).X * baseScale.X * num2;
                            if (vector.X - position.X + num4 > maxWidth)
                            {
                                vector.X = position.X;
                                vector.Y += (float)font.LineSpacing * num3 * baseScale.Y;
                                result.Y = Math.Max(result.Y, vector.Y);
                                num3 = 0f;
                            }
                        }

                        if (num3 < num2)
                            num3 = num2;

                        spriteBatch.DrawString(font, array2[k], vector, color, rotation, origin, baseScale * textSnippet.Scale * num2, SpriteEffects.None, 0f);
                        Vector2 vector2 = font.MeasureString(array2[k]);
                        if (vec.Between(vector, vector + vector2))
                            num = i;

                        vector.X += vector2.X * baseScale.X * num2;
                        result.X = Math.Max(result.X, vector.X);
                    }

                    if (array.Length > 1 && flag)
                    {
                        vector.Y += (float)font.LineSpacing * num3 * baseScale.Y;
                        vector.X = position.X;
                        result.Y = Math.Max(result.Y, vector.Y);
                        num3 = 0f;
                    }

                    flag = true;
                }
            }

            hoveredSnippet = num;
            return result;
        }

        public static List<(string line, Vector2 drawPos, Vector2 origin, float scale)> GetRectangleStringParameters(
            Rectangle rectangle,
            DynamicSpriteFont font,
            string text,
            float? minimumScale = null,
            float? maxScale = null,
            float? extraScale = null,
            TextAlignment alignment = TextAlignment.Middle,
            Vector2? offset = null,
            float verticalSpacing = 0)
        {
            string[] strings = text.Split('\n');
            List<(string line, Vector2 drawPos, Vector2 origin, float scale)> results = [];

            if (strings.Length == 0)
                return results;

            float availableSpace = rectangle.Height - ((strings.Length - 1) * verticalSpacing);
            float lineHeight = availableSpace / strings.Length;

            for (int i = 0; i < strings.Length; i++)
            {
                string line = strings[i];
                Rectangle designatedArea = new(rectangle.X, (int)(rectangle.Y + (i * (verticalSpacing + lineHeight))), rectangle.Width, (int)lineHeight);

                Vector2 textSize = font.MeasureString(line);
                Vector2 ratio = designatedArea.Size() / textSize;

                float scale = Math.Min(ratio.X, ratio.Y);
                if (minimumScale.HasValue)
                    scale = Math.Max(scale, minimumScale.Value);

                if (maxScale.HasValue)
                    scale = Math.Min(scale, maxScale.Value);

                Vector2 origin = alignment switch
                {
                    TextAlignment.Left => new Vector2(0, textSize.Y * 0.5f),
                    TextAlignment.Middle => textSize * 0.5f,
                    TextAlignment.Right => new Vector2(textSize.X, textSize.Y * 0.5f),
                    _ => textSize * 0.5f
                };

                Vector2 drawPos = alignment switch
                {
                    TextAlignment.Left => new(designatedArea.Left, designatedArea.Center().Y),
                    TextAlignment.Middle => designatedArea.Center(),
                    TextAlignment.Right => new(designatedArea.Right, designatedArea.Center().Y),
                    _ => designatedArea.Center()

                };

                if (offset.HasValue)
                    drawPos += offset.Value;

                if (extraScale.HasValue)
                    scale *= extraScale.Value;

                results.Add(new(line, drawPos, origin, scale));
            }

            return results;
        }

        public static void DrawOutlinedStringInRectangle(this SpriteBatch spriteBatch,
            Rectangle rectangle,
            DynamicSpriteFont font,
            Color color,
            Color outlineColor,
            string text,
            float stroke = 2f,
            float? minimumScale = null,
            float? maxScale = null,
            float extraScale = 1f,
            TextAlignment alignment = TextAlignment.Middle,
            Vector2? offset = null,
            float verticalSpacing = 0,
            bool clipBounds = true)
        {
            var results = GetRectangleStringParameters(rectangle.CreateMargin((int)(stroke * 0.5f)), font, text, minimumScale, maxScale, extraScale, alignment, offset, verticalSpacing);

            bool cachedClip = spriteBatch.GraphicsDevice.RasterizerState.ScissorTestEnable;
            Rectangle cachedClipArea = spriteBatch.GraphicsDevice.ScissorRectangle;

            if (clipBounds)
            {
                spriteBatch.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
                spriteBatch.End();

                raster.ScissorTestEnable = true;
                matrix.Decompose(out var scale, out _, out var translation);

                rectangle = new(
                    (int)(rectangle.X * scale.X + translation.X),
                    (int)(rectangle.Y * scale.Y + translation.Y),
                    (int)(rectangle.Width * scale.X),
                    (int)(rectangle.Height * scale.Y));

                spriteBatch.GraphicsDevice.ScissorRectangle = Rectangle.Intersect(cachedClipArea, rectangle);

                spriteBatch.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
            }

            if (spriteBatch.GraphicsDevice.ScissorRectangle != Rectangle.Empty)
                foreach (var (line, drawPos, origin, scale) in results)
                    spriteBatch.DrawOutlinedString(font, line, drawPos, origin, scale, stroke, outlineColor, color);

            if (clipBounds)
            {
                spriteBatch.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
                spriteBatch.End();

                raster.ScissorTestEnable = cachedClip;
                spriteBatch.GraphicsDevice.ScissorRectangle = cachedClipArea;

                spriteBatch.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
            }
        }

        public static void DrawStringInRectangle(this SpriteBatch spriteBatch,
            Rectangle rectangle,
            DynamicSpriteFont font,
            Color color,
            string text,
            float? minimumScale = null,
            float? maxScale = null,
            float extraScale = 1f,
            TextAlignment alignment = TextAlignment.Middle,
            Vector2? offset = null,
            float verticalSpacing = 0,
            bool clipBounds = true)
        {
            var results = GetRectangleStringParameters(rectangle, font, text, minimumScale, maxScale, extraScale, alignment, offset, verticalSpacing);

            bool cachedClip = spriteBatch.GraphicsDevice.RasterizerState.ScissorTestEnable;
            Rectangle cachedClipArea = spriteBatch.GraphicsDevice.ScissorRectangle;

            if (clipBounds)
            {
                spriteBatch.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
                spriteBatch.End();

                raster.ScissorTestEnable = true;
                matrix.Decompose(out var scale, out _, out var translation);

                rectangle = new(
                    (int)(rectangle.X * scale.X + translation.X),
                    (int)(rectangle.Y * scale.Y + translation.Y),
                    (int)(rectangle.Width * scale.X),
                    (int)(rectangle.Height * scale.Y));

                spriteBatch.GraphicsDevice.ScissorRectangle = Rectangle.Intersect(cachedClipArea, rectangle);

                spriteBatch.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
            }

            if (spriteBatch.GraphicsDevice.ScissorRectangle != Rectangle.Empty)
                foreach (var (line, drawPos, origin, scale) in results)
                    spriteBatch.DrawString(font, line, drawPos, color, 0f, origin, scale, SpriteEffects.None, 0f);

            if (clipBounds)
            {
                spriteBatch.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
                spriteBatch.End();

                raster.ScissorTestEnable = cachedClip;
                spriteBatch.GraphicsDevice.ScissorRectangle = cachedClipArea;

                spriteBatch.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
            }
        }

        public static void DrawOutlinedString(this SpriteBatch spriteBatch,
           SpriteFont font,
           string line,
           Vector2 drawPos,
           Vector2 origin,
           float scale,
           float stroke = 2f,
           Color? outlineColor = null,
           Color? textColor = null)
        {
            Color strokeColor = outlineColor ?? Color.Black;
            Color color = textColor ?? Color.White;

            spriteBatch.DrawString(font, line, drawPos + new Vector2(-stroke, 0f), strokeColor, 0f, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, line, drawPos + new Vector2(stroke, 0f), strokeColor, 0f, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, line, drawPos + new Vector2(0f, stroke), strokeColor, 0f, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, line, drawPos + new Vector2(0f, -stroke), strokeColor, 0f, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, line, drawPos, color, 0f, origin, scale, SpriteEffects.None, 0f);
        }

        public static void DrawOutlinedString(this SpriteBatch spriteBatch,
            DynamicSpriteFont font,
            string line,
           Vector2 drawPos,
           Vector2 origin,
           float scale,
           float stroke = 2f,
           Color? outlineColor = null,
           Color? textColor = null)
        {
            Color strokeColor = outlineColor ?? Color.Black;
            Color color = textColor ?? Color.White;

            spriteBatch.DrawString(font, line, drawPos + new Vector2(-stroke, 0f), strokeColor, 0f, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, line, drawPos + new Vector2(stroke, 0f), strokeColor, 0f, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, line, drawPos + new Vector2(0f, stroke), strokeColor, 0f, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, line, drawPos + new Vector2(0f, -stroke), strokeColor, 0f, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, line, drawPos, color, 0f, origin, scale, SpriteEffects.None, 0f);
        }

        /// <summary>
        /// Draws a 9-patch rectangle to the specified rectangle with the specified color.
        /// </summary>
        public static void DrawPatchRectangle(this SpriteBatch spriteBatch, PatchRectangle patchRectangle, Rectangle rectangle, Color? color = null)
        {
            Color drawColor = color ?? Color.White;

            int rightStart = patchRectangle.Asset.Width - patchRectangle.Right;
            int bottomStart = patchRectangle.Asset.Height - patchRectangle.Bottom;

            Rectangle patchTopLeft = new(0, 0, patchRectangle.Left, patchRectangle.Top);
            Rectangle patchTopRight = new(rightStart, 0, patchRectangle.Right, patchRectangle.Top);
            Rectangle patchBottomRight = new(rightStart, bottomStart, patchRectangle.Right, patchRectangle.Bottom);
            Rectangle patchBottomLeft = new(0, bottomStart, patchRectangle.Left, patchRectangle.Bottom);

            int edgeHeight = patchRectangle.Asset.Height - patchRectangle.Bottom - patchRectangle.Top;
            int edgeWidth = patchRectangle.Asset.Width - patchRectangle.Right - patchRectangle.Left;

            Rectangle patchTop = new(patchRectangle.Left, 0, edgeWidth, patchRectangle.Top);
            Rectangle patchRight = new(rightStart, patchRectangle.Top, patchRectangle.Right, edgeHeight);
            Rectangle patchBottom = new(patchRectangle.Left, bottomStart, edgeWidth, patchRectangle.Bottom);
            Rectangle patchLeft = new(0, patchRectangle.Top, patchRectangle.Left, edgeHeight);

            Rectangle patchCenter = new(patchRectangle.Left, patchRectangle.Top, edgeWidth, edgeHeight);

            Rectangle targetCenter = new(
                rectangle.Location.X + patchRectangle.Left,
                rectangle.Location.Y + patchRectangle.Top,
                rectangle.Width - patchRectangle.Right - patchRectangle.Left,
                rectangle.Height - patchRectangle.Bottom - patchRectangle.Top);

            Rectangle targetTop = new(targetCenter.Left, rectangle.Top, targetCenter.Width, patchRectangle.Top);
            Rectangle targetRight = new(targetCenter.Right, targetCenter.Top, patchRectangle.Right, targetCenter.Height);
            Rectangle targetBottom = new(targetCenter.Left, targetCenter.Bottom, targetCenter.Width, patchRectangle.Bottom);
            Rectangle targetLeft = new(rectangle.Left, targetCenter.Top, patchRectangle.Left, targetCenter.Height);

            Vector2 targetTopLeft = rectangle.Location.ToVector2();
            Vector2 targetTopRight = new(targetCenter.Right, rectangle.Top);
            Vector2 targetBottomRight = new(targetCenter.Right, targetCenter.Bottom);
            Vector2 targetBottomLeft = new(rectangle.Left, targetCenter.Bottom);

            spriteBatch.Draw(patchRectangle, targetCenter, patchCenter, drawColor);

            // Draw edges in clockwise order
            if (patchRectangle.RepeatEdges)
            {
                for (int i = 0; i < targetTop.Width; i += patchTop.Height)
                {
                    int drawPos = targetTop.Left + i;
                    int targetWidth = targetTop.Right - drawPos;

                    patchTop.Width = Math.Min(patchTop.Width, targetWidth);
                    spriteBatch.Draw(patchRectangle, new Vector2(drawPos, targetTop.Top), patchTop, drawColor);
                }

                for (int i = 0; i < targetRight.Height; i += patchRight.Height)
                {
                    int drawPos = targetRight.Top + i;
                    int targetHeight = targetRight.Bottom - drawPos;

                    patchRight.Height = Math.Min(patchRight.Height, targetHeight);
                    spriteBatch.Draw(patchRectangle, new Vector2(targetLeft.Left, drawPos), patchRight, drawColor);
                }

                for (int i = targetBottom.Width - patchBottom.Width; i > -patchBottom.Width; i -= patchBottom.Width)
                {
                    int drawPos = targetBottom.Left + i;
                    int targetWidth = drawPos + patchBottom.Width;

                    if (targetWidth < patchBottom.Width)
                    {
                        patchBottom.X += patchBottom.Width - targetWidth;
                        patchBottom.Width = targetWidth;
                        drawPos = targetBottom.Left;
                    }

                    spriteBatch.Draw(patchRectangle, new Vector2(drawPos, targetBottom.Top), patchBottom, drawColor);
                }

                for (int i = targetLeft.Height - patchLeft.Height; i > -patchLeft.Height; i -= patchLeft.Height)
                {
                    int drawPos = targetLeft.Top + i;
                    int targetHeight = drawPos + patchLeft.Height;

                    if (targetHeight < patchLeft.Height)
                    {
                        patchLeft.Y += patchLeft.Height - targetHeight;
                        patchLeft.Height = targetHeight;
                        drawPos = targetLeft.Top;
                    }

                    spriteBatch.Draw(patchRectangle, new Vector2(targetLeft.Left, drawPos), patchLeft, drawColor);
                }
            }

            else
            {
                spriteBatch.Draw(patchRectangle, targetTop, patchTop, drawColor);
                spriteBatch.Draw(patchRectangle, targetRight, patchRight, drawColor);
                spriteBatch.Draw(patchRectangle, targetBottom, patchBottom, drawColor);
                spriteBatch.Draw(patchRectangle, targetLeft, patchLeft, drawColor);
            }

            spriteBatch.Draw(patchRectangle, targetTopLeft, patchTopLeft, drawColor);
            spriteBatch.Draw(patchRectangle, targetTopRight, patchTopRight, drawColor);
            spriteBatch.Draw(patchRectangle, targetBottomRight, patchBottomRight, drawColor);
            spriteBatch.Draw(patchRectangle, targetBottomLeft, patchBottomLeft, drawColor);
        }
    }
}
