using Terraria.GameContent.Events;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class DefeatOOAT1 : VanillaQuest
{
    public override bool CheckCompletion() => DD2Event.DownedInvasionT1;
}