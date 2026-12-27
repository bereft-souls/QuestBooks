using QuestBooks.Systems;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;

namespace QuestBooks.Assets
{
    /// <summary>
    /// Contains easy access to assets from the QuestBooks mod.
    /// </summary>
    public class QuestAssets : ModSystem
    {
        public static LazyTexture MagicPixel { get; } = new("Terraria/Images/MagicPixel", true);
        public static LazyTexture BigPixel { get; } = new("BigPixel");

        public static PatchRectangle SimpleRectangle { get; } = new("Simple9Patch", new Point(4, 4));
        public static PatchRectangle SimpleRectangleHovered { get; } = new("Simple9PatchHovered", new Point(4, 4));

        public static PatchRectangle SelectedRectangle { get; } = new("Selected9Patch", new Point(4, 4));
        public static PatchRectangle SelectedRectangleHovered { get; } = new("Selected9PatchHovered", new Point(4, 4));

        #region QuestLog

        public static LazyTexture QuestBookIcon { get; } = new("QuestLog/QuestBookIcon");
        public static LazyTexture QuestBookOutline { get; } = new("QuestLog/QuestBookOutline");
        public static LazyTexture NotificationMark { get; } = new("QuestLog/Notification");
        public static LazyTexture ProgressBanner { get; } = new("QuestLog/ProgressBanner");
        public static LazyTexture CompletedBanner { get; } = new("QuestLog/CompletedBanner");
        public static LazyTexture CompletedCrown { get; } = new("QuestLog/CompletedCrown");

        public static LazyTexture TerrariaLogo { get; } = new("QuestLog/TerrariaLogo");
        public static LazyTexture TerrariaLogoOutline { get; } = new("QuestLog/TerrariaLogoOutline");

        public static LazyTexture ClosedBook { get; } = new("QuestLog/ClosedBook");
        public static LazyTexture ClosedBookOutline { get; } = new("QuestLog/ClosedBookOutline");
        public static LazyTexture CoverTree { get; } = new("QuestLog/CoverTree");
        public static LazyTexture QuestLogCanvas { get; } = new("QuestLog/QuestLogCanvas");
        public static LazyTexture PageFlippingSheet { get; } = new("QuestLog/PageFlippingSheet");
        public static LazyTexture ResizeIndicator { get; } = new("QuestLog/ResizeIndicator");
        public static LazyTexture BackToCover { get; } = new("QuestLog/BackToCover");

        public static LazyTexture BookTab { get; } = new("QuestLog/BookTab");
        public static LazyTexture BookTabBorder { get; } = new("QuestLog/BookTabBorder");
        public static LazyTexture BookTabGradient { get; } = new("QuestLog/BookTabGradient");

        public static LazyTexture BookScroll { get; } = new("QuestLog/BookScroll");
        public static LazyTexture BookScrollBorder { get; } = new("QuestLog/BookScrollBorder");
        public static LazyTexture ChapterScroll { get; } = new("QuestLog/ChapterScroll");
        public static LazyTexture ChapterScrollBorder { get; } = new("QuestLog/ChapterScrollBorder");

        public static LazyShader FadedEdges { get; } = new("FadedEdges");
        public static LazyShader StraightEdges { get; } = new("StraightEdges");
        public static LazyShader Grayscale { get; } = new("Grayscale");

        #endregion

        #region Elements

        public static LazyTexture MissingIcon { get; } = new("Elements/QuestionMark", immediateLoad: false);
        public static LazyTexture MissingIconOutline { get; } = new("Elements/QuestionMarkOutline", immediateLoad: false);
        public static LazyTexture Connector { get; } = new("Elements/Connector");
        public static LazyTexture ConnectorPoint { get; } = new("Elements/ConnectorPoint");
        public static LazyTexture ConnectorArrow { get; } = new("Elements/ConnectorArrow");

        public static LazyTexture SmallQuest { get; } = new("Quests/Small");
        public static LazyTexture MediumQuest { get; } = new("Quests/Medium");
        public static LazyTexture LargeQuest { get; } = new("Quests/Large");

        public static LazyTexture QuestJump { get; } = new("Quests/Diamond");

        /// <summary>
        /// Requests a quest element texture, passing the path through <see cref="DynamicKeys.Find"/> so tokens such as <c>[evil]</c> are replaced.<br/>
        /// Call this each time the texture is needed rather than caching the result, so the texture follows its keys.
        /// </summary>
        public static Asset<Texture2D> RequestQuestTexture(string path) => ModContent.Request<Texture2D>(DynamicKeys.Find(path, ModContent.HasAsset));

        #endregion

        #region Designer

        public static LazyTexture ToggleDesigner { get; } = new("Designer/ToggleDesigner", immediateLoad: false);
        public static LazyTexture ToggleDesignerHovered { get; } = new("Designer/ToggleDesignerHovered", immediateLoad: false);

        public static LazyTexture AddButton { get; } = new("Designer/AddButton", immediateLoad: false);
        public static LazyTexture AddButtonHovered { get; } = new("Designer/AddButtonHovered", immediateLoad: false);

        public static LazyTexture DeleteButton { get; } = new("Designer/DeleteButton", immediateLoad: false);
        public static LazyTexture DeleteButtonHovered { get; } = new("Designer/DeleteButtonHovered", immediateLoad: false);

        public static LazyTexture MoveButton { get; } = new("Designer/MoveButton", immediateLoad: false);
        public static LazyTexture MoveButtonHovered { get; } = new("Designer/MoveButtonHovered", immediateLoad: false);

        public static LazyTexture ExportButton { get; } = new("Designer/ExportButton", immediateLoad: false);
        public static LazyTexture ExportButtonHovered { get; } = new("Designer/ExportButtonHovered", immediateLoad: false);

        public static LazyTexture ImportButton { get; } = new("Designer/ImportButton", immediateLoad: false);
        public static LazyTexture ImportButtonHovered { get; } = new("Designer/ImportButtonHovered", immediateLoad: false);

        public static LazyTexture ShiftingCanvas { get; } = new("Designer/ShiftingCanvas", immediateLoad: false);
        public static LazyTexture ShiftingCanvasHovered { get; } = new("Designer/ShiftingCanvasHovered", immediateLoad: false);
        public static LazyTexture CanvasCorner { get; } = new("Designer/CanvasCorner", immediateLoad: false);
        public static LazyTexture CanvasCenter { get; } = new("Designer/CanvasCenter", immediateLoad: false);

        public static LazyTexture ToggleGrid { get; } = new("Designer/ToggleGrid", immediateLoad: false);
        public static LazyTexture ToggleGridHovered { get; } = new("Designer/ToggleGridHovered", immediateLoad: false);

        public static LazyTexture ToggleBackdropEnabled { get; } = new("Designer/ToggleBackdropEnabled", immediateLoad: false);
        public static LazyTexture ToggleBackdropEnabledHovered { get; } = new("Designer/ToggleBackdropEnabledHovered", immediateLoad: false);

        public static LazyTexture ToggleBackdropDisabled { get; } = new("Designer/ToggleBackdropDisabled", immediateLoad: false);
        public static LazyTexture ToggleBackdropDisabledHovered { get; } = new("Designer/ToggleBackdropDisabledHovered", immediateLoad: false);

        public static LazyTexture GridSnapping { get; } = new("Designer/GridSnapping", immediateLoad: false);
        public static LazyTexture GridSnappingHovered { get; } = new("Designer/GridSnappingHovered", immediateLoad: false);

        public static LazyTexture GridSize { get; } = new("Designer/GridSize", immediateLoad: false);
        public static LazyTexture GridSizeHovered { get; } = new("Designer/GridSizeHovered", immediateLoad: false);

        public static LazyTexture ZoomScale { get; } = new("Designer/ZoomScale", immediateLoad: false);
        public static LazyTexture ZoomScaleHovered { get; } = new("Designer/ZoomScaleHovered", immediateLoad: false);

        public static LazyTexture ScaleUp { get; } = new("Designer/ScaleUp", immediateLoad: false);
        public static LazyTexture ScaleUpHovered { get; } = new("Designer/ScaleUpHovered", immediateLoad: false);

        public static LazyTexture ScaleDown { get; } = new("Designer/ScaleDown", immediateLoad: false);
        public static LazyTexture ScaleDownHovered { get; } = new("Designer/ScaleDownHovered", immediateLoad: false);

        public static LazyTexture ToolOutline { get; } = new("Designer/ToolOutline", immediateLoad: false);

        public static LazyTexture DisplayMidpoint { get; } = new("Designer/DisplayMidpoint", immediateLoad: false);
        public static LazyTexture DisplayMidpointHovered { get; } = new("Designer/DisplayMidpointHovered", immediateLoad: false);

        public static LazyTexture MoveBounds { get; } = new("Designer/MoveBounds", immediateLoad: false);
        public static LazyTexture MoveBoundsHovered { get; } = new("Designer/MoveBoundsHovered", immediateLoad: false);

        public static LazyTexture ShiftBookUp { get; } = new("Designer/ShiftBookUp", immediateLoad: false);
        public static LazyTexture ShiftBookUpHovered { get; } = new("Designer/ShiftBookUpHovered", immediateLoad: false);
        public static LazyTexture ShiftBookDown { get; } = new("Designer/ShiftBookDown", immediateLoad: false);
        public static LazyTexture ShiftBookDownHovered { get; } = new("Designer/ShiftBookDownHovered", immediateLoad: false);

        public static LazyTexture TogglePreview { get; } = new("Designer/TogglePreview", immediateLoad: false);
        public static LazyTexture TogglePreviewHovered { get; } = new("Designer/TogglePreviewHovered", immediateLoad: false);
        public static LazyTexture ToggleProperties { get; } = new("Designer/ToggleProperties", immediateLoad: false);
        public static LazyTexture TogglePropertiesHovered { get; } = new("Designer/TogglePropertiesHovered", immediateLoad: false);

        #endregion

        public override void PostSetupContent()
        {
            // Don't load assets on server.
            if (Main.dedServ)
                return;

            // Force an early load of lazy assets.
            foreach (var property in typeof(QuestAssets).GetProperties().Where(p => p.PropertyType.IsAssignableTo(typeof(ILazy))))
            {
                var asset = (ILazy)property.GetValue(null);

                if (asset.ImmediateLoad)
                    asset.WaitAction();
            }
        }
    }

    public class PatchRectangle(string asset, int leftWidth, int rightWidth, int topWidth, int bottomWidth, bool repeatEdges) : LazyTexture(asset)
    {
        public PatchRectangle(string asset, Point cornerSize) :
            this(asset, cornerSize.X, cornerSize.X, cornerSize.Y, cornerSize.Y, false)
        { }

        public PatchRectangle(string asset, Point topLeft, Point bottomRight) :
            this(asset, topLeft.X, bottomRight.X, topLeft.Y, bottomRight.Y, false)
        { }

        public PatchRectangle(string asset, Point cornerSize, bool repeatEdges) :
            this(asset, cornerSize.X, cornerSize.X, cornerSize.Y, cornerSize.Y, repeatEdges)
        { }

        public PatchRectangle(string asset, Point topLeft, Point bottomRight, bool repeatEdges) :
            this(asset, topLeft.X, bottomRight.X, topLeft.Y, bottomRight.Y, repeatEdges)
        { }

        public int Left { get; init; } = leftWidth;
        public int Right { get; init; } = rightWidth;
        public int Top { get; init; } = topWidth;
        public int Bottom { get; init; } = bottomWidth;
        public bool RepeatEdges { get; init; } = repeatEdges;
    }

    public class LazyTexture(string asset, bool fullString = false, bool immediateLoad = true) :
        LazyAsset<Texture2D>($"{(fullString ? "" : "QuestBooks/Assets/Textures/")}{asset}", immediateLoad)
    { }

    public class LazyShader(string asset) :
        LazyAsset<Effect>($"QuestBooks/Assets/Shaders/{asset}")
    { }

    public class LazyAsset<T>(string asset, bool immediateLoad = true) : Lazy<Asset<T>>(() => ModContent.Request<T>(asset)), ILazy
        where T : class
    {
        public Asset<T> ContentAsset => Value;
        public T Asset => Value.Value;
        public Action WaitAction => Value.Wait;
        public bool ImmediateLoad { get; } = immediateLoad;

        public static implicit operator T(LazyAsset<T> lazyAsset) => lazyAsset.Asset;
        public static implicit operator Asset<T>(LazyAsset<T> lazyAsset) => lazyAsset.ContentAsset;
    }

    public interface ILazy
    {
        public bool ImmediateLoad { get; }
        public Action WaitAction { get; }
    }
}
