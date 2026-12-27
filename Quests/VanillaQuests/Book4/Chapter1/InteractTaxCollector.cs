namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class InteractTaxCollector : VanillaQuest
{
    /// <summary>
    ///     The amount of gold coins the player must collect from taxes at once in order to complete the
    ///     quest.
    /// </summary>
    public static readonly int Coins = Item.buyPrice(0, 25);

    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => false;

    public class InteractTaxCollectorCheck : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.TaxCollector;

        // This runs right before the coins are handed out. Their amount is adjusted by happiness.
        public override void OnChatButtonClicked(NPC npc, bool firstButton)
        {
            var player = Main.LocalPlayer;

            if (!firstButton || (int)(player.taxMoney / player.currentShoppingSettings.PriceAdjustment) < Coins)
                return;

            QuestBooksMod.CompleteQuest<InteractTaxCollector>();
        }
    }
}