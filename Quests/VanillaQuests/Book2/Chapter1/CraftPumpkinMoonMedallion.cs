using QuestBooks.Quests.QuestSystems;

namespace QuestBooks.Quests.VanillaQuests.Book2.Chapter1;

public class CraftPumpkinMoonMedallion : VanillaQuest
{
    public override bool CheckCompletion() => false;

    public class CraftPumpkinMoonMedallionCheck() : CraftItemHook<CraftPumpkinMoonMedallion>(ItemID.PumpkinMoonMedallion);
}