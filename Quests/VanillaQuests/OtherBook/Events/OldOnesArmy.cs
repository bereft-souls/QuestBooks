using Terraria.GameContent.Events;

namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatOOAT1 : VanillaQuest
{
    public override bool CheckCompletion() => DD2Event.DownedInvasionT1;
}

public class DefeatOOAT2 : VanillaQuest
{
    public override bool CheckCompletion() => DD2Event.DownedInvasionT2;
}

public class DefeatOOAT3 : VanillaQuest
{
    public override bool CheckCompletion() => DD2Event.DownedInvasionT3;
}