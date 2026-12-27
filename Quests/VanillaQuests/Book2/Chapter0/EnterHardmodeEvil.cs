namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter0;

public class EnterHardmodeEvil : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.hardMode && (Main.LocalPlayer.ZoneCrimson || Main.LocalPlayer.ZoneCorrupt);
}