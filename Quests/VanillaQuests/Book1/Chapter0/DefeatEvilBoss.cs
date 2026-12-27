namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

/// <summary>
/// Defeat the Eater of Worlds or the Brain of Cthulhu, whichever the world has.<br/>
/// Its icon (<c>DefeatEvilBoss_[evil]</c>), title and contents follow the <c>evil</c> dynamic key; see <see cref="Systems.DynamicKeys"/>.
/// </summary>
public class DefeatEvilBoss : VanillaQuest
{
    public override string TitleKey => this.GetLocalizationKey("Title_[evil]");

    public override string ContentsKey => this.GetLocalizationKey("Contents_[evil]");

    public override bool CheckCompletion() => NPC.downedBoss2;
}
