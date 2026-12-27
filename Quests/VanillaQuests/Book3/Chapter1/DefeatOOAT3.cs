using Terraria.GameContent.Events;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class DefeatOOAT3 : VanillaQuest
{
    public override bool CheckCompletion() => DD2Event.DownedInvasionT3;
}