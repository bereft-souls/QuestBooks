using Terraria.GameContent;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class InteractTownNPCMaxHappiness : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    // Same condition as the Leading Landlord achievement.
    public override bool CheckCompletion() => Main.LocalPlayer.TalkNPC is not null && Main.LocalPlayer.currentShoppingSettings.PriceAdjustment <= ShopHelper.MaxHappinessAchievementPriceMultiplier;
}