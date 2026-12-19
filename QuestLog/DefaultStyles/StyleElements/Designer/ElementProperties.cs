using QuestBooks.Assets;
using QuestBooks.QuestLog.DefaultElements;
using SDL2;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Localization;

namespace QuestBooks.QuestLog.DefaultStyles
{
    public partial class BasicQuestLogStyle
    {
        private QuestLogElement lastElement = null;
        private bool previewElementInfo = false;

        private static object MemberHash(MemberInfo memberInfo) => memberInfo is FieldInfo field ? field.FieldHandle : memberInfo;

        /// <summary>
        /// The connectors removed along with <paramref name="element"/> when it is deleted: its own lines, or itself if it is a line.
        /// </summary>
        protected static Connector[] AttachedConnectors(QuestLogElement element) => element switch
        {
            Connector connector => [connector],
            IConnectable connectable => [.. connectable.Connections],
            _ => []
        };

        /// <summary>
        /// Removes an element and its attached connectors from <paramref name="chapter"/>, unhooking the connectors from both of their ends.<br/>
        /// Works on the given chapter even when another one is open, so it is safe to call from undo/redo.
        /// </summary>
        protected void DeleteElement(QuestChapter chapter, QuestLogElement element, Connector[] attached)
        {
            chapter.Elements.Remove(element);
            foreach (Connector connector in attached)
            {
                chapter.Elements.Remove(connector);
                connector.Source?.Connections.Remove(connector);
                connector.Destination?.Connections.Remove(connector);
            }

            // Lets custom elements clean up anything else; their connections are already gone
            element.OnDelete();

            if (SelectedElement == element || attached.Contains(SelectedElement))
                SelectedElement = null;

            SortedElements = null;
        }

        /// <summary>
        /// Undoes <see cref="DeleteElement"/>: puts the element and its connectors back (appended to the end of the chapter) and rehooks the connectors to their ends.
        /// </summary>
        protected void RestoreElement(QuestChapter chapter, QuestLogElement element, Connector[] attached)
        {
            if (!chapter.Elements.Contains(element))
                chapter.Elements.Add(element);

            foreach (Connector connector in attached)
            {
                if (!chapter.Elements.Contains(connector))
                    chapter.Elements.Add(connector);

                if (connector.Source is not null && !connector.Source.Connections.Contains(connector))
                    connector.Source.Connections.Add(connector);

                if (connector.Destination is not null && !connector.Destination.Connections.Contains(connector))
                    connector.Destination.Connections.Add(connector);
            }

            SortedElements = null;
        }

        private static readonly object[] defaultMembers = typeof(QuestLogElement)
            .GetProperties().Cast<MemberInfo>().Concat(typeof(QuestLogElement).GetFields().Cast<MemberInfo>())
            .Select(MemberHash).ToArray();

        private readonly Dictionary<Type, Dictionary<MemberInfo, MemberBundle>> elementTypeMembers = [];
        private readonly Dictionary<MemberBundle, Rectangle> memberBoxes = [];
        private MemberInfo selectedMember = null;
        private bool memberValueAccepted = false;
        private int memberScrollOffset = 0;
        private bool holdingPaste = false;
        private bool holdingMove = false;

        private class MemberBundle(MemberInfo memberInfo, string value, string tooltip, Func<string> getter, Func<string, bool> setter, object converter)
        {
            public MemberInfo MemberInfo = memberInfo;
            public string Value = value;
            public string Tooltip = tooltip;
            public Func<string> Getter = getter;
            public Func<string, bool> Setter = setter;
            public object Converter = converter;
        }

        private void HandleElementProperties(Rectangle area, Vector2 mousePosition)
        {
            Point mouseCanvas = mousePosition.ToPoint();

            if (previewElementInfo)
            {
                DrawTasks.Add(sb =>
                {
                    Action layerAction = null;
                    SelectedElement.DrawInfoPage(sb, mousePosition, ref layerAction);
                    ExtraInferfaceLayerMods.Add(layerAction);
                });

                goto DrawPreviewButton;
            }

            Rectangle elementProperties = area.CookieCutter(new(0f, 0.05f), new(0.95f, 0.8f));
            Rectangle deleteElement = elementProperties.CookieCutter(new(-0.9f, 1.075f), new(0.1f, 0.06f));
            Rectangle moveElement = deleteElement.CookieCutter(new(3.5f, 0f), Vector2.One);
            Rectangle propertyTitle = elementProperties.CookieCutter(new(-0.13f, -1.06f), new(0.85f, 0.1f));

            bool deleteElementHovered = false;
            bool moveElementHovered = false;

            if (deleteElement.Contains(mouseCanvas))
            {
                deleteElementHovered = true;
                MouseTooltip = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.DeleteElement");

                if (LeftMouseJustReleased)
                {
                    // Display a pop up to make sure the user wants to delete the book
                    SDL.SDL_MessageBoxData message = new()
                    {
                        window = Main.instance.Window.Handle,
                        title = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.ConfirmDeleteElementTitle"),
                        message = Language.GetText("Mods.QuestBooks.Tooltips.Designer.ConfirmDeleteElementMessage").Format(SelectedElement.GetType().Name),
                        flags = SDL.SDL_MessageBoxFlags.SDL_MESSAGEBOX_WARNING,
                        numbuttons = 2,
                        buttons = [
                            new SDL.SDL_MessageBoxButtonData()
                            {
                                buttonid = 2,
                                flags = SDL.SDL_MessageBoxButtonFlags.SDL_MESSAGEBOX_BUTTON_ESCAPEKEY_DEFAULT,
                                text = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.No")
                            },
                            new SDL.SDL_MessageBoxButtonData()
                            {
                                buttonid = 1,
                                flags = SDL.SDL_MessageBoxButtonFlags.SDL_MESSAGEBOX_BUTTON_RETURNKEY_DEFAULT,
                                text = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.Yes")
                            }
                        ]
                    };

                    SoundEngine.PlaySound(SoundID.MenuOpen);
                    int result = SDL.SDL_ShowMessageBox(ref message, out int buttonId);

                    // If okay...
                    if (result == 0 && buttonId == 1)
                    {
                        var chapter = SelectedChapter;
                        var element = SelectedElement;

                        // Deleting also removes every line attached to the element, so remember them to bring back on undo
                        Connector[] attached = AttachedConnectors(element);

                        DeleteElement(chapter, element, attached);
                        questInfoSwipeOffset = -questInfoTarget.Height;
                        SoundEngine.PlaySound(SoundID.MenuTick);

                        AddHistory(() =>
                        {
                            RestoreElement(chapter, element, attached);
                        }, () =>
                        {
                            DeleteElement(chapter, element, attached);
                        });

                        return;
                    }

                    else
                        SoundEngine.PlaySound(SoundID.MenuClose);
                }
            }

            if (moveElement.Contains(mouseCanvas))
            {
                moveElementHovered = true;
                MouseTooltip = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.MoveElement");

                if (LeftMouseJustReleased)
                {
                    if (placingElement == SelectedElement)
                        return;

                    placingElement = SelectedElement;
                    SelectedChapter.Elements.Remove(SelectedElement);
                    SortedElements = null;
                    SoundEngine.PlaySound(SoundID.MenuTick);
                    return;
                }
            }

            bool TryGetCanvasPosition(QuestLogElement element, out MemberInfo member)
            {
                var property = element.GetType().GetProperty("CanvasPosition", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                if (property is not null && property.CanRead && property.CanWrite && property.PropertyType == typeof(Vector2))
                {
                    member = property;
                    return true;
                }

                var field = element.GetType().GetField("CanvasPosition", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                if (field is not null && field.FieldType == typeof(Vector2))
                {
                    member = field;
                    return true;
                }

                member = null;
                return false;
            }

            Vector2 CanvasPosition(QuestLogElement element, MemberInfo member) => member is PropertyInfo property ? (Vector2)property.GetValue(element) : (Vector2)(member as FieldInfo).GetValue(element);

            void SetCanvasPosition(QuestLogElement element, MemberInfo member, Vector2 value)
            {
                if (member is PropertyInfo property)
                    property.SetValue(element, value);

                else
                    (member as FieldInfo).SetValue(element, value);
            }

            if (SelectedElement is not null)
            {
                if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Left))
                {
                    if (!holdingMove && TryGetCanvasPosition(SelectedElement, out var member))
                    {
                        Vector2 direction = new(-1f, 0f);

                        if (Main.keyState.PressingShift())
                            direction *= gridSize;

                        SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) + direction);
                        AddHistory(() =>
                        {
                            SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) - direction);
                        }, () =>
                        {
                            SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) + direction);
                        });
                    }

                    holdingMove = true;
                }

                else if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Right))
                {
                    if (!holdingMove && TryGetCanvasPosition(SelectedElement, out var member))
                    {
                        Vector2 direction = new(1f, 0f);

                        if (Main.keyState.PressingShift())
                            direction *= gridSize;

                        SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) + direction);
                        AddHistory(() =>
                        {
                            SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) - direction);
                        }, () =>
                        {
                            SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) + direction);
                        });
                    }

                    holdingMove = true;
                }

                else if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Up))
                {
                    if (!holdingMove && TryGetCanvasPosition(SelectedElement, out var member))
                    {
                        Vector2 direction = new(0f, -1f);

                        if (Main.keyState.PressingShift())
                            direction *= gridSize;

                        SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) + direction);
                        AddHistory(() =>
                        {
                            SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) - direction);
                        }, () =>
                        {
                            SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) + direction);
                        });
                    }

                    holdingMove = true;
                }

                else if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Down))
                {
                    if (!holdingMove && TryGetCanvasPosition(SelectedElement, out var member))
                    {
                        Vector2 direction = new(0f, 1f);

                        if (Main.keyState.PressingShift())
                            direction *= gridSize;

                        SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) + direction);
                        AddHistory(() =>
                        {
                            SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) - direction);
                        }, () =>
                        {
                            SetCanvasPosition(SelectedElement, member, CanvasPosition(SelectedElement, member) + direction);
                        });
                    }

                    holdingMove = true;
                }

                else
                    holdingMove = false;
            }

            DrawTasks.Add(sb =>
            {
                Texture2D texture = deleteElementHovered ? QuestAssets.DeleteButtonHovered : QuestAssets.DeleteButton;
                sb.Draw(texture, deleteElement.Center(), null, Color.White, 0f, texture.Size() * 0.5f, 1f, SpriteEffects.None, 0f);

                texture = moveElementHovered ? QuestAssets.MoveButtonHovered : QuestAssets.MoveButton;
                sb.Draw(texture, moveElement.Center(), null, Color.White, 0f, texture.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
            });

            //AddRectangle(elementProperties, Color.Red);            
            DrawTasks.Add(sb => sb.DrawOutlinedStringInRectangle(propertyTitle, FontAssets.DeathText.Value, Color.White, Color.Black, "Element Properties:", alignment: Utilities.TextAlignment.Left, clipBounds: false));

            // Alright, there's a lot going on here...
            var elementType = SelectedElement.GetType();
            Dictionary<MemberInfo, MemberBundle> members = [];

            if (!elementTypeMembers.TryGetValue(elementType, out members))
            {
                // Set up a collection for this element type's members
                elementTypeMembers.Add(elementType, []);
                var ignoredAttribute = typeof(QuestLogElement.HideInDesignerAttribute);

                // Get all public instanced properties and fields
                var properties = elementType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
                var fields = elementType.GetFields(BindingFlags.Instance | BindingFlags.Public);

                // Get all members not implemented by the default ChapterElement class
                IEnumerable<MemberInfo> memberInfos = properties.Where(x => x.CanWrite).Cast<MemberInfo>().Concat(fields.Cast<MemberInfo>())
                    .Where(x => !defaultMembers.Contains(MemberHash(x)))
                    .Where(x => Attribute.GetCustomAttribute(x, ignoredAttribute) is null);

                foreach (var memberInfo in memberInfos)
                {
                    // Check if the element has been tagged to use a custom converter
                    QuestLogElement.UseConverterAttribute attribute = Attribute
                        .GetCustomAttribute(memberInfo, typeof(QuestLogElement.UseConverterAttribute))
                        as QuestLogElement.UseConverterAttribute;

                    // These act as simplified get-set methods regardless of whether
                    // the member is a field or property
                    Func<object> getter;
                    Action<object> setter;
                    Type memberType;

                    if (memberInfo is FieldInfo field)
                    {
                        getter = () => field.GetValue(SelectedElement);
                        setter = (value) => field.SetValue(SelectedElement, value);
                        memberType = field.FieldType;
                    }
                    else
                    {
                        PropertyInfo property = memberInfo as PropertyInfo;
                        getter = () => property.GetValue(SelectedElement);
                        setter = (value) => property.SetValue(SelectedElement, value);
                        memberType = property.PropertyType;
                    }

                    // First check for an attributed converter,
                    // then check if we have a default converter for the type
                    var converterType = (attribute is not null && attribute.PropertyConverterType.IsAssignableTo(
                        typeof(QuestLogElement.IMemberConverter<>).MakeGenericType(memberType))) ?
                        attribute.PropertyConverterType :
                        QuestLogElement.DefaultConverters.GetValueOrDefault(memberType, null);

                    // If no converter works, skip over
                    if (converterType is null)
                        continue;

                    // Get the converter
                    var converter = Activator.CreateInstance(converterType);

                    // Get the conversion methods
                    MethodInfo toString = converterType.GetMethod("Convert", BindingFlags.Instance | BindingFlags.Public, [memberType]);
                    MethodInfo fromString = converterType.GetMethod("TryParse", BindingFlags.Instance | BindingFlags.Public, [typeof(string), memberType.MakeByRefType()]);

                    // The getter is used to initially populate fields
                    string elementGetter() => (string)toString.Invoke(converter, [getter()]);

                    // The setter wraps in a TryParse so that we know whether it worked
                    bool elementSetter(string value)
                    {
                        object[] param = [value, default];

                        if ((bool)fromString.Invoke(converter, param))
                        {
                            setter(param[1]);
                            return true;
                        }

                        return false;
                    }

                    string tooltipKey = Attribute.GetCustomAttribute(memberInfo, typeof(TooltipAttribute)) is TooltipAttribute tooltip ?
                        tooltip.LocalizationKey :
                        null;

                    // Set up the member modification methods
                    elementTypeMembers[elementType].Add(memberInfo, new(memberInfo, "", tooltipKey, elementGetter, elementSetter, converter));
                }

                // Re-get the members now that they've been added
                members = elementTypeMembers[elementType];
            }

            // Re-populate values if switching elements and reset the scroll position
            if (SelectedElement != lastElement)
            {
                foreach (MemberBundle bundle in members.Values)
                {
                    var field = bundle.Converter.GetType().GetField("CallingElement", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                    if (field is not null && field.FieldType == typeof(QuestLogElement))
                        field.SetValue(bundle.Converter, SelectedElement);

                    else
                    {
                        var property = bundle.Converter.GetType().GetProperty("CallingElement", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                        if (property is not null && property.PropertyType == typeof(QuestLogElement) && property.CanWrite)
                            property.SetValue(bundle.Converter, SelectedElement);
                    }

                    bundle.Value = bundle.Getter();
                }

                memberScrollOffset = 0;
            }

            // Clear the current boxes
            lastElement = SelectedElement;
            memberBoxes.Clear();

            // Add boxes for each modifiable member
            Rectangle memberBox = elementProperties.CreateScaledMargin(0.01f).CookieCutter(new(0f, -0.88f), new(1f, 0.1f));
            foreach (MemberInfo member in members.Keys)
            {
                memberBoxes.Add(members[member], memberBox);
                memberBox = memberBox.CookieCutter(new(0f, 2.25f), Vector2.One);
            }

            // Scroll if applicable
            if (elementProperties.Contains(mouseCanvas))
            {
                int data = PlayerInput.ScrollWheelDeltaForUI;

                if (data != 0)
                {
                    int scrollAmount = data / 6;
                    int initialOffset = memberScrollOffset;
                    memberScrollOffset += scrollAmount;

                    Rectangle lastBox = memberBoxes.Values.Last();
                    int minScrollValue = -(lastBox.Bottom - (elementProperties.Height + elementProperties.Y));

                    memberScrollOffset = minScrollValue < 0 ? int.Clamp(memberScrollOffset, minScrollValue, 0) : 0;
                }
            }

            DrawTasks.Add(sb =>
            {
                sb.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
                sb.End();

                // We use a transformation matrix here so we need to be careful
                Rectangle scissor = new(
                    (int)(elementProperties.X * TargetScale),
                    (int)(elementProperties.Y * TargetScale),
                    (int)(elementProperties.Width * TargetScale),
                    (int)(elementProperties.Height * TargetScale));

                // Scissor out the member area
                sb.GraphicsDevice.ScissorRectangle = scissor;
                raster.ScissorTestEnable = true;

                sb.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
            });

            // Used for selected members to flash red/yellow
            float colorLerp = (float)(Main.timeForVisualEffects % 60);

            if (colorLerp > 30)
                colorLerp -= (colorLerp % 30) * 2;

            colorLerp /= 30f;

            // Return on enter or escape
            if (selectedMember is not null)
            {
                CancelChat = true;
                if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Enter) || Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape))
                    selectedMember = null;
            }

            foreach (var (bundle, box) in memberBoxes)
            {
                // Apply scroll offset
                box.Offset(0, memberScrollOffset);

                // Designated area for value and name
                Rectangle typeArea = box.CookieCutter(new(0.3f, 0f), new(0.7f, 1f));
                Rectangle memberArea = box.CookieCutter(new(-0.72f, 0f), new(0.28f, 1f));

                // Draw the name
                AddRectangle(typeArea, Color.Gray * 0.6f, fill: true);
                DrawTasks.Add(sb => sb.DrawOutlinedStringInRectangle(
                    memberArea.CookieCutter(new(0f, 0.25f), Vector2.One),
                    FontAssets.DeathText.Value,
                    Color.White, Color.Black,
                    $"{bundle.MemberInfo.Name}:",
                    alignment: Utilities.TextAlignment.Left,
                    clipBounds: false));

                // Self explanatory
                bool selected = bundle.MemberInfo == selectedMember;
                bool clearInput = false;

                if (memberArea.Contains(mouseCanvas))
                {
                    if (bundle.Tooltip is not null)
                        MouseTooltip = Language.GetTextValue(bundle.Tooltip);
                }

                if (typeArea.Contains(mouseCanvas))
                {
                    // If we clicked a new member, start editing it
                    // If we clicked the same one, stop editing it
                    if (LeftMouseJustReleased)
                    {
                        MemberInfo member = selected ? null : bundle.MemberInfo;
                        selectedMember = member;
                        memberValueAccepted = true;
                        selected = member is not null;
                        SoundEngine.PlaySound(SoundID.MenuTick);
                    }

                    if (RightMouseJustReleased && selected)
                        clearInput = true;
                }

                // If we were editing and clicked somewhere else, stop editing
                else if (selected && LeftMouseJustReleased)
                {
                    selectedMember = null;
                    selected = false;
                }

                // Modify the selected member
                if (selected)
                {
                    DrawTasks.Add(_ =>
                    {
                        PlayerInput.WritingText = true;
                        Main.instance.HandleIME();
                    });

                    string value = bundle.Value;
                    bool pasting = Main.keyState.PressingControl() && Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.V);

                    string newValue = Main.GetInputText(clearInput || (pasting && !holdingPaste) ? "" : value);
                    holdingPaste = pasting;

                    // Only do parsing on new values (every frame would be ridiculous)
                    if (value != newValue)
                    {
                        SoundEngine.PlaySound(SoundID.MenuTick);
                        memberValueAccepted = bundle.Setter(newValue);
                        bundle.Value = newValue;
                    }

                    // Yellow for OK, red for invalid
                    Color boxColor = memberValueAccepted ? Color.Yellow : Color.Red;
                    AddRectangle(typeArea, Color.Lerp(Color.Black, boxColor, colorLerp));
                }

                // Hovering
                else if (typeArea.Contains(mouseCanvas))
                    AddRectangle(typeArea, Color.LightGray);

                // Standard
                else
                    AddRectangle(typeArea, Color.Black);

                // Draw the element value
                DrawTasks.Add(sb => sb.DrawOutlinedStringInRectangle(
                    typeArea.CreateScaledMargin(0.01f).CookieCutter(new(0f, 0.25f), Vector2.One),
                    FontAssets.DeathText.Value,
                    Color.White, Color.Black,
                    bundle.Value,
                    clipBounds: true,
                    minimumScale: 0.4f,
                    alignment: Utilities.TextAlignment.Right,
                    offset: new(-2f, 0f)));
            }

            DrawTasks.Add(sb =>
            {
                sb.GetDrawParameters(out var blend, out var sampler, out var depth, out var raster, out var effect, out var matrix);
                sb.End();

                // Undo our rectangle
                sb.GraphicsDevice.ScissorRectangle = new(0, 0, Main.screenWidth, Main.screenHeight);
                raster.ScissorTestEnable = false;

                sb.Begin(SpriteSortMode.Deferred, blend, sampler, depth, raster, effect, matrix);
            });

        DrawPreviewButton:

            Rectangle previewToggle = area.CookieCutter(new(0.82f, -0.87f), new(0.125f, 0.075f));
            bool previewHovered = false;

            if (previewToggle.Contains(mouseCanvas))
            {
                MouseTooltip = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.TogglePreview");
                previewHovered = true;

                if (LeftMouseJustReleased)
                    previewElementInfo = !previewElementInfo;
            }

            Texture2D texture =
                previewElementInfo ?
                previewHovered ? QuestAssets.TogglePropertiesHovered : QuestAssets.ToggleProperties :
                previewHovered ? QuestAssets.TogglePreviewHovered : QuestAssets.TogglePreview;

            DrawTasks.Add(sb => sb.Draw(texture, previewToggle.Center(), null, Color.White, 0f, texture.Size() * 0.5f, 1f, SpriteEffects.None, 0f));
        }
    }
}
