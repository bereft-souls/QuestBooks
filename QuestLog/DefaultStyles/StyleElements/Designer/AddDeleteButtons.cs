using QuestBooks.Assets;
using QuestBooks.QuestLog.DefaultChapters;
using QuestBooks.QuestLog.DefaultQuestBooks;
using QuestBooks.Systems;
using SDL2;
using Terraria.Audio;
using Terraria.Localization;

namespace QuestBooks.QuestLog.DefaultStyles
{
    public partial class BasicQuestLogStyle
    {
        private void HandleAddDeleteButtons(Rectangle books, Rectangle chapters, Rectangle questArea)
        {
            if (SelectedElement is not null)
                return;

            // Rectangles for adding and deleting
            Rectangle addBook = books.CookieCutter(new(0, -1.05f), new(0.25f, 0.05f));
            Rectangle addChapter = chapters.CookieCutter(new(0, -1.05f), new(0.25f, 0.05f));
            Rectangle deleteBook = books.CookieCutter(new(0.85f, 1.05f), new(0.15f, 0.035f));
            Rectangle deleteChapter = chapters.CookieCutter(new(-0.84f, 1.05f), new(0.15f, 0.035f));

            bool addBookHovered = false;
            bool addChapterHovered = false;
            bool deleteBookHovered = false;
            bool deleteChapterHovered = false;

            if (addBook.Contains(MouseCanvas))
            {
                MouseTooltip = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.AddBook");
                addBookHovered = true;

                // Add new questbook with placeholder localization key
                if (LeftMouseJustReleased)
                {
                    TabBook newBook = new() { NameKey = $"Mods.{QuestBooksMod.DesignerMod.Name}.QuestBooks.Book{QuestManager.QuestBooks.Count}.Name" };
                    QuestManager.QuestBooks.Add(newBook);
                    SoundEngine.PlaySound(SoundID.MenuTick);

                    Action restoreReferences = null;
                    AddHistory(() =>
                    {
                        restoreReferences = QuestManager.RemoveBook(newBook);
                        if (newBook == SelectedBook)
                            SelectBook(null);
                    }, () =>
                    {
                        QuestManager.QuestBooks.Add(newBook);
                        restoreReferences?.Invoke();
                    });
                }
            }

            else if (addChapter.Contains(MouseCanvas))
            {
                MouseTooltip = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.AddChapter");
                addChapterHovered = true;

                // Add new chapter with placeholder localization key
                if (LeftMouseJustReleased && SelectedBook is not null)
                {
                    int bookIndex = QuestManager.QuestBooks.Contains(SelectedBook) ? QuestManager.QuestBooks.IndexOf(SelectedBook) : 0;
                    ScrollChapter newLine = new() { NameKey = $"Mods.{QuestBooksMod.DesignerMod.Name}.QuestBooks.Book{bookIndex}.Chapter{SelectedBook.Chapters.Count}" };
                    var book = SelectedBook;
                    book.Chapters.Add(newLine);
                    SoundEngine.PlaySound(SoundID.MenuTick);

                    Action restoreReferences = null;
                    AddHistory(() =>
                    {
                        restoreReferences = QuestManager.RemoveChapter(book, newLine);
                        if (SelectedChapter == newLine)
                            SelectChapter(null);
                    }, () =>
                    {
                        book.Chapters.Add(newLine);
                        restoreReferences?.Invoke();
                    });
                }
            }

            else if (deleteBook.Contains(MouseCanvas))
            {
                MouseTooltip = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.DeleteBook");
                deleteBookHovered = true;

                if (LeftMouseJustReleased && SelectedBook is not null)
                {
                    // Display a pop up to make sure the user wants to delete the book
                    SDL.SDL_MessageBoxData message = new()
                    {
                        window = Main.instance.Window.Handle,
                        title = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.ConfirmDeleteBookTitle"),
                        message = Language.GetText("Mods.QuestBooks.Tooltips.Designer.ConfirmDeleteBookMessage").Format(SelectedBook.DisplayName),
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
                        var book = SelectedBook;
                        int index = QuestManager.QuestBooks.IndexOf(book);

                        // Jumps that targeted this book are reset; undoing the deletion points them back at it
                        Action restoreReferences = QuestManager.RemoveBook(book);
                        SelectBook(null);
                        SoundEngine.PlaySound(SoundID.MenuTick);

                        AddHistory(() =>
                        {
                            QuestManager.QuestBooks.Insert(Math.Clamp(index, 0, QuestManager.QuestBooks.Count), book);
                            restoreReferences?.Invoke();
                        }, () =>
                        {
                            restoreReferences = QuestManager.RemoveBook(book);
                            if (book == SelectedBook)
                                SelectBook(null);
                        });
                    }

                    else
                        SoundEngine.PlaySound(SoundID.MenuClose);
                }
            }

            else if (deleteChapter.Contains(MouseCanvas))
            {
                MouseTooltip = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.DeleteChapter");
                deleteChapterHovered = true;

                if (LeftMouseJustReleased && (SelectedBook?.Chapters.Contains(SelectedChapter) ?? false))
                {
                    // Display a pop up to make sure the user wants to delete the chapter
                    SDL.SDL_MessageBoxData message = new()
                    {
                        window = Main.instance.Window.Handle,
                        title = Language.GetTextValue("Mods.QuestBooks.Tooltips.Designer.ConfirmDeleteChapterTitle"),
                        message = Language.GetText("Mods.QuestBooks.Tooltips.Designer.ConfirmDeleteChapterMessage").Format(SelectedChapter.DisplayName),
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
                        var book = SelectedBook;
                        var chapter = SelectedChapter;
                        int index = book.Chapters.IndexOf(chapter);

                        // Jumps that targeted this chapter are reset; undoing the deletion points them back at it
                        Action restoreReferences = QuestManager.RemoveChapter(book, chapter);
                        SelectChapter(null);

                        SoundEngine.PlaySound(SoundID.MenuTick);

                        AddHistory(() =>
                        {
                            book.Chapters.Insert(Math.Clamp(index, 0, book.Chapters.Count), chapter);
                            restoreReferences?.Invoke();
                        }, () =>
                        {
                            restoreReferences = QuestManager.RemoveChapter(book, chapter);
                            if (chapter == SelectedChapter)
                                SelectChapter(null);
                        });
                    }

                    else
                        SoundEngine.PlaySound(SoundID.MenuClose);
                }
            }

            DrawTasks.Add(sb =>
            {
                Texture2D addButton = QuestAssets.AddButton;
                Texture2D addHovered = QuestAssets.AddButtonHovered;
                Texture2D deleteButton = QuestAssets.DeleteButton;
                Texture2D deleteHovered = QuestAssets.DeleteButtonHovered;

                float addScale = addBook.Width / (float)addButton.Width;
                float deleteScale = deleteBook.Width / (float)deleteButton.Width;

                if (addBookHovered)
                    sb.Draw(addHovered, addBook.Center(), null, Color.White, 0f, addHovered.Size() * 0.5f, addScale, SpriteEffects.None, 0f);
                else
                    sb.Draw(addButton, addBook.Center(), null, Color.White, 0f, addButton.Size() * 0.5f, addScale, SpriteEffects.None, 0f);

                if (SelectedBook is not null)
                {
                    if (deleteBookHovered)
                        sb.Draw(deleteHovered, deleteBook.Center(), null, Color.White, 0f, deleteHovered.Size() * 0.5f, deleteScale, SpriteEffects.None, 0f);
                    else
                        sb.Draw(deleteButton, deleteBook.Center(), null, Color.White, 0f, deleteButton.Size() * 0.5f, deleteScale, SpriteEffects.None, 0f);

                    if (addChapterHovered)
                        sb.Draw(addHovered, addChapter.Center(), null, Color.White, 0f, addHovered.Size() * 0.5f, addScale, SpriteEffects.None, 0f);
                    else
                        sb.Draw(addButton, addChapter.Center(), null, Color.White, 0f, addButton.Size() * 0.5f, addScale, SpriteEffects.None, 0f);

                    if (SelectedBook.Chapters.Contains(SelectedChapter))
                    {
                        if (deleteChapterHovered)
                            sb.Draw(deleteHovered, deleteChapter.Center(), null, Color.White, 0f, deleteHovered.Size() * 0.5f, deleteScale, SpriteEffects.None, 0f);
                        else
                            sb.Draw(deleteButton, deleteChapter.Center(), null, Color.White, 0f, deleteButton.Size() * 0.5f, deleteScale, SpriteEffects.None, 0f);
                    }

                    else
                        sb.Draw(deleteButton, deleteChapter.Center(), null, Color.White * 0.5f, 0f, deleteButton.Size() * 0.5f, deleteScale, SpriteEffects.None, 0f);
                }

                else
                {
                    sb.Draw(addButton, addChapter.Center(), null, Color.White * 0.5f, 0f, addButton.Size() * 0.5f, addScale, SpriteEffects.None, 0f);
                    sb.Draw(deleteButton, deleteBook.Center(), null, Color.White * 0.5f, 0f, deleteButton.Size() * 0.5f, deleteScale, SpriteEffects.None, 0f);
                    sb.Draw(deleteButton, deleteChapter.Center(), null, Color.White * 0.5f, 0f, deleteButton.Size() * 0.5f, deleteScale, SpriteEffects.None, 0f);
                }
            });
        }
    }
}
