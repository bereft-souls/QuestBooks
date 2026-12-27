using Terraria.ModLoader.IO;

namespace QuestBooks.Quests.VanillaQuests;

/// <summary>
/// Intended for internal QuestBooks use.<br/>
/// Shorthands the localization category based on namespace instead of <c>QuestBooks</c>.
/// </summary>

public abstract class VanillaQuest : Quest
{
    private string _localizationCategory = null;

    public override string TextureCategory => $"{Mod.Name}/Assets/Textures/Quests/InfoPages";

    public override string LocalizationCategory
    {
        get
        {
            _localizationCategory ??= GetType().Namespace[GetType().Namespace.LastIndexOf("Book")..];
            return _localizationCategory;
        }
    }
}

/// <summary>
/// Intended for internal QuestBooks use.<br/>
/// Acts as a quest that is marked as completed once it has been opened.
/// </summary>
public abstract class InfoQuest : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    // Only the last viewed quest is tracked, so that quests can be marked incomplete without instantly completing again.
    public static Type InfoType = null!;

    public override void MakeSimpleInfoPage(out string title, out string contents, out Texture2D texture)
    {
        base.MakeSimpleInfoPage(out title, out contents, out texture);
        InfoType = this.GetType();
    }

    public override bool CheckCompletion() => InfoType == this.GetType();

    // Players are saved when leaving a world, so this keeps the last viewed quest from completing for the next character.
    public override void SaveProgress(TagCompound tag) => InfoType = null;
}

internal class Placeholder : Quest
{
    public override bool CheckCompletion() => true;

    public override string LocalizationCategory => "Tooltips";
}