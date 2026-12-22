using ReLogic.Content;
using ReLogic.Graphics;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.UI.Chat;

namespace QuestBooks.Systems
{
    /// <summary>
    /// Registers two chat tags that draw NPCs inline with text, in chat and in quest text alike:
    /// <list type="bullet">
    /// <item><c>[npc:Name]</c> draws the NPC's animated bestiary portrait.</item>
    /// <item><c>[npchead:Name]</c> draws the NPC's map head: its town NPC head if it has one, otherwise its boss head.</item>
    /// </list>
    /// <c>Name</c> is an NPC ID (<c>22</c>), a vanilla <see cref="NPCID"/> name (<c>Guide</c>),
    /// or a modded NPC's class name, either qualified (<c>ModName/ClassName</c>) or bare when no other mod uses that name.<br/>
    /// Both glyphs shrink to fit the height of a line of text, but keep their own width. Hovering one shows the NPC's name.<br/>
    /// A tag that names no known NPC, or an NPC with nothing to draw, is left in the text as written.
    /// </summary>
    public sealed class NPCGlyphs : ModSystem
    {
        /// <summary>
        /// The height of a line, at scale 1, that glyphs fit into. Matches the box item glyphs reserve.
        /// </summary>
        public const float LineHeight = 24f;

        /// <summary>
        /// The blank space on either side of a glyph, at scale 1.
        /// </summary>
        public const float SidePadding = 2f;

        private static readonly Dictionary<string, int> resolvedNames = [];
        private static readonly Dictionary<int, PortraitRenderer> portraits = [];

        public override void Load()
        {
            if (Main.dedServ)
                return;

            ChatManager.Register<NPCTagHandler>("npc");
            ChatManager.Register<NPCHeadTagHandler>("npchead");
        }

        public override void Unload()
        {
            if (Main.dedServ)
                return;

            var handlers = (ConcurrentDictionary<string, ITagHandler>)typeof(ChatManager)
                .GetField("_handlers", BindingFlags.NonPublic | BindingFlags.Static)
                .GetValue(null);

            handlers.TryRemove("npc", out _);
            handlers.TryRemove("npchead", out _);

            resolvedNames.Clear();

            var renderers = new List<PortraitRenderer>(portraits.Values);
            portraits.Clear();

            Main.QueueMainThreadAction(() =>
            {
                foreach (var renderer in renderers)
                {
                    Main.ContentThatNeedsRenderTargets.Remove(renderer);
                    renderer.Reset();
                }
            });
        }

        /// <summary>
        /// Finds the NPC net ID a tag names. See <see cref="NPCGlyphs"/> for the accepted forms.
        /// </summary>
        public static bool TryResolve(string name, out int netId)
        {
            name = name.Trim();

            if (!resolvedNames.TryGetValue(name, out netId))
            {
                netId = Resolve(name);
                resolvedNames[name] = netId;
            }

            return netId != 0;
        }

        private static int Resolve(string name)
        {
            if (int.TryParse(name, out int id))
                return id != 0 && ContentSamples.NpcsByNetId.ContainsKey(id) ? id : 0;

            if (NPCID.Search.TryGetId(name, out id))
                return id;

            if (ModContent.TryFind(name, out ModNPC qualified))
                return qualified.Type;

            // A bare class name only counts when exactly one mod uses it
            ModNPC match = null;
            foreach (var modNPC in ModContent.GetContent<ModNPC>())
            {
                if (modNPC.Name != name)
                    continue;

                if (match is not null)
                    return 0;

                match = modNPC;
            }

            return match?.Type ?? 0;
        }

        private static string OriginalTag(string tag, string options, string text) =>
            string.IsNullOrEmpty(options) ? $"[{tag}:{text}]" : $"[{tag}/{options}:{text}]";

        /// <summary>
        /// Lays out a glyph of the given size in a line, and draws it unless only measuring.
        /// </summary>
        private static Vector2 DrawGlyph(SpriteBatch spriteBatch, Texture2D texture, Rectangle source, Vector2 position, float scale, bool draw)
        {
            float lineHeight = LineHeight * scale;

            // Fit the height of the line, but never draw larger than life, like item glyphs
            float fit = source.Height > 0 ? Math.Min(scale, lineHeight / source.Height) : scale;
            float width = source.Width * fit;
            Vector2 size = new(width + SidePadding * 2f * scale, lineHeight);

            if (!draw || texture is null)
                return size;

            Vector2 center = position + new Vector2(size.X, lineHeight) * 0.5f;

            // Shrinking pixel art with point sampling drops whole rows, so smooth it instead
            bool smooth = fit < 1f;
            spriteBatch.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);

            if (smooth)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, blend, SamplerState.LinearClamp, depth, raster, effect, matrix);
            }

            spriteBatch.Draw(texture, center, source, Color.White, 0f, source.Size() * 0.5f, fit, SpriteEffects.None, 0f);

            if (smooth)
            {
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
            }

            return size;
        }

        /// <summary>
        /// The NPC's head as the minimap shows it: a town NPC head, else a boss head.
        /// </summary>
        private static bool TryGetHead(int netId, out Asset<Texture2D> head)
        {
            NPC sample = ContentSamples.NpcsByNetId[netId];
            head = null;

            // Town NPC heads start at 1
            int townHead = TownNPCProfiles.GetHeadIndexSafe(sample);
            if (townHead > 0 && townHead < TextureAssets.NpcHead.Length)
                head = TextureAssets.NpcHead[townHead];

            else
            {
                int bossHead = sample.GetBossHeadTextureIndex();
                if (bossHead >= 0 && bossHead < TextureAssets.NpcHeadBoss.Length)
                    head = TextureAssets.NpcHeadBoss[bossHead];
            }

            return head is not null;
        }

        private abstract class NPCSnippet : TextSnippet
        {
            protected readonly int netId;

            protected NPCSnippet(int netId)
            {
                this.netId = netId;
                Text = $"[{Lang.GetNPCNameValue(netId)}]";
                CheckForHover = true;
                DeleteWhole = true;
            }

            protected abstract Texture2D Texture { get; }

            protected abstract Rectangle Source { get; }

            /// <summary>
            /// Called when the glyph is actually drawn, before <see cref="Texture"/> is read.
            /// </summary>
            protected virtual void OnDraw() { }

            /// <summary>
            /// The text shown when the glyph is hovered.
            /// </summary>
            protected virtual string HoverText => Lang.GetNPCNameValue(netId);

            // Hovered like an item glyph: a stand-in item whose whole tooltip is the hover text
            public override void OnHover()
            {
                Item nameplate = new(ModContent.ItemType<NPCNameplate>());
                nameplate.SetNameOverride(HoverText);

                Main.HoverItem = nameplate;
                Main.instance.MouseText(nameplate.Name, nameplate.rare, 0);
            }

            public override bool UniqueDraw(bool justCheckingString, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default, Color color = default, float scale = 1f)
            {
                // Black is the outline pass, which glyphs skip, as item glyphs do. Only RGB counts:
                // mouse text gives its outline the text's pulsing alpha, so it isn't exactly Color.Black
                bool draw = !justCheckingString && (color.R != 0 || color.G != 0 || color.B != 0);

                if (draw)
                    OnDraw();

                size = DrawGlyph(spriteBatch, draw ? Texture : null, Source, position, scale, draw);
                return true;
            }

            public override float GetStringLength(DynamicSpriteFont font) => DrawGlyph(null, null, Source, Vector2.Zero, Scale, false).X;
        }

        private sealed class NPCTagHandler : ITagHandler
        {
            public TextSnippet Parse(string text, Color baseColor = default, string options = null)
            {
                if (!TryResolve(text, out int netId))
                    return new TextSnippet(OriginalTag("npc", options, text));

                if (!portraits.TryGetValue(netId, out var renderer))
                {
                    renderer = new PortraitRenderer(netId);
                    portraits[netId] = renderer;
                    Main.ContentThatNeedsRenderTargets.Add(renderer);
                }

                // A portrait that drew nothing at all has nothing to show
                if (renderer.Failed)
                    return new TextSnippet(OriginalTag("npc", options, text));

                return new PortraitSnippet(netId, renderer) { Color = baseColor };
            }
        }

        private sealed class PortraitSnippet(int netId, PortraitRenderer renderer) : NPCSnippet(netId)
        {
            // Until the portrait is first measured it takes no room, and it settles into place a frame later
            protected override Rectangle Source => renderer.Bounds ?? Rectangle.Empty;

            protected override Texture2D Texture => renderer.IsReady ? renderer.GetTarget() : null;

            protected override void OnDraw() => renderer.Request();

            // The NPC's map head follows its name, when it has one
            protected override string HoverText => TryGetHead(netId, out _) ? $"{base.HoverText} [npchead:{netId}] " : base.HoverText;

            public override float GetStringLength(DynamicSpriteFont font)
            {
                renderer.Request();
                return base.GetStringLength(font);
            }
        }

        private sealed class NPCHeadTagHandler : ITagHandler
        {
            public TextSnippet Parse(string text, Color baseColor = default, string options = null)
            {
                if (!TryResolve(text, out int netId) || !TryGetHead(netId, out var head))
                    return new TextSnippet(OriginalTag("npchead", options, text));

                return new HeadSnippet(netId, head) { Color = baseColor };
            }
        }

        private sealed class HeadSnippet(int netId, Asset<Texture2D> head) : NPCSnippet(netId)
        {
            protected override Texture2D Texture => head.IsLoaded ? head.Value : null;

            protected override Rectangle Source => head.IsLoaded ? head.Value.Bounds : Rectangle.Empty;
        }

        /// <summary>
        /// Renders an NPC's bestiary portrait into its own target before each frame it is asked for,
        /// so the glyph can be drawn as one texture wherever text goes, render targets included.
        /// </summary>
        private sealed class PortraitRenderer(int netId) : ARenderTargetContentByRequest
        {
            // Frames of animation measured together, so the glyph's size holds steady as it animates
            private const int MeasuredFrames = 60;

            // Faint glows and trails at the edges shouldn't shrink the NPC itself
            private const byte VisibleAlpha = 16;

            private IEntryIcon icon;
            private int targetSize;

            /// <summary>
            /// The visible part of the target, once measured.
            /// </summary>
            public Rectangle? Bounds { get; private set; }

            /// <summary>
            /// Whether the portrait threw or drew nothing visible.
            /// </summary>
            public bool Failed { get; private set; }

            protected override void HandleUseReqest(GraphicsDevice device, SpriteBatch spriteBatch)
            {
                if (Failed)
                    return;

                try
                {
                    Main.instance.LoadNPC(NPCID.FromNetId(netId));
                    icon ??= CreateIcon();

                    if (targetSize == 0)
                        targetSize = EstimateTargetSize();

                    PrepareARenderTarget_AndListenToEvents(ref _target, device, targetSize, targetSize, RenderTargetUsage.PreserveContents);
                    var previousTargets = device.GetRenderTargets();

                    if (Bounds is null)
                    {
                        RenderFrames(device, spriteBatch, MeasuredFrames);
                        device.SetRenderTargets(previousTargets);
                        Bounds = Measure();

                        if (Bounds.Value.IsEmpty)
                        {
                            Failed = true;
                            return;
                        }
                    }

                    RenderFrames(device, spriteBatch, 1);
                    device.SetRenderTargets(previousTargets);
                    _wasPrepared = true;
                }

                catch (Exception e)
                {
                    Failed = true;
                    QuestBooksMod.Instance.Logger.Warn($"Could not draw the [npc:] glyph for NPC {netId}", e);
                }
            }

            private IEntryIcon CreateIcon()
            {
                // The bestiary's own icon carries any special AI values its portrait is posed with
                var entryIcon = Main.BestiaryDB.FindEntryByNPCID(netId)?.Icon;
                return entryIcon?.CreateClone() ?? new UnlockableNPCEntryIcon(netId);
            }

            private int EstimateTargetSize()
            {
                int type = NPCID.FromNetId(netId);
                NPC sample = ContentSamples.NpcsByNetId[netId];

                var texture = TextureAssets.Npc[type];
                float width = texture.Width();
                float height = texture.Height() / (float)Math.Max(1, Main.npcFrameCount[type]);
                float scale = Math.Max(1f, sample.scale);
                Vector2 offset = Vector2.Zero;

                if (NPCID.Sets.NPCBestiaryDrawOffset.TryGetValue(netId, out var modifiers))
                {
                    scale = Math.Max(scale, Math.Max(modifiers.Scale, modifiers.PortraitScale ?? 0f));
                    offset = modifiers.Position;

                    // Load the portrait's own texture now, so the first measured frames don't miss it
                    if (modifiers.CustomTexturePath is string path)
                    {
                        var custom = ModContent.HasAsset(path)
                            ? ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad)
                            : Main.Assets.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad);

                        width = Math.Max(width, custom.Width());
                        height = Math.Max(height, custom.Height());
                    }
                }

                float needed = Math.Max(width, height) * scale * 2f + Math.Max(Math.Abs(offset.X), Math.Abs(offset.Y)) * 2f + 96f;
                return Math.Clamp((int)needed, 64, 2048);
            }

            private void RenderFrames(GraphicsDevice device, SpriteBatch spriteBatch, int frames)
            {
                device.SetRenderTarget(_target);
                device.Clear(Color.Transparent);

                var info = new BestiaryUICollectionInfo { UnlockState = BestiaryEntryUnlockState.CanShowPortraitOnly_1 };
                var settings = new EntryIconDrawSettings { iconbox = new Rectangle(0, 0, targetSize, targetSize), IsPortrait = true };

                for (int i = 0; i < frames; i++)
                {
                    icon.Update(info, settings.iconbox, settings);

                    spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Matrix.Identity);

                    try
                    {
                        icon.Draw(info, spriteBatch, settings);
                    }

                    finally
                    {
                        spriteBatch.End();
                    }
                }
            }

            private Rectangle Measure()
            {
                var pixels = new Color[targetSize * targetSize];
                _target.GetData(pixels);

                int left = targetSize, top = targetSize, right = -1, bottom = -1;
                for (int y = 0; y < targetSize; y++)
                {
                    for (int x = 0; x < targetSize; x++)
                    {
                        if (pixels[y * targetSize + x].A < VisibleAlpha)
                            continue;

                        left = Math.Min(left, x);
                        right = Math.Max(right, x);
                        top = Math.Min(top, y);
                        bottom = Math.Max(bottom, y);
                    }
                }

                return right < 0 ? Rectangle.Empty : new Rectangle(left, top, right - left + 1, bottom - top + 1);
            }
        }
    }

    /// <summary>
    /// Never obtainable: NPC glyphs set it as the hovered item, named after their NPC, so hovering one shows a tooltip just like an item glyph.
    /// Its tooltip is only its name.
    /// </summary>
    public sealed class NPCNameplate : ModItem
    {
        public override string Texture => "QuestBooks/Assets/Textures/BigPixel";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 0;

        public override void ModifyTooltips(List<TooltipLine> tooltips) => tooltips.RemoveAll(line => line.Name != "ItemName");
    }
}
