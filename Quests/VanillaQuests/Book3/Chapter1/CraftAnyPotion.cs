using QuestBooks.Quests.QuestSystems;
using QuestBooks.Systems;
using Terraria.DataStructures;

namespace QuestBooks.Quests.VanillaQuests.Book3.Chapter1;

public class CraftAnyPotion : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class CraftAnyPotionCheck() : CraftItemHook(OnCraft)
    {
        private static void OnCraft(Item item, RecipeItemCreationContext context)
        {
            var usesHerbs = context.Recipe.requiredItem.Exists(static ingredient => GetHerbs.Herbs[ingredient.type]);

            if (!usesHerbs || !context.Recipe.HasTile(TileID.Bottles))
                return;

            QuestBooksMod.CompleteQuest<CraftAnyPotion>();
        }
    }
}