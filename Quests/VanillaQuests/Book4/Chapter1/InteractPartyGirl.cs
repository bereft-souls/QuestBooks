using Terraria.GameContent.Events;

namespace QuestBooks.Quests.VanillaQuests.Book4.Chapter1;

public class InteractPartyGirl : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => BirthdayParty.PartyIsUp && Main.LocalPlayer.TalkNPC?.type == NPCID.PartyGirl;
}