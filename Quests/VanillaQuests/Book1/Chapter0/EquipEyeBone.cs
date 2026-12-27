namespace QuestBooks.Quests.VanillaQuests.Book1.Chapter0;

public class EquipEyeBone : VanillaQuest
{
    public override QuestType QuestType => QuestType.Player;

    public override bool CheckCompletion() => Main.LocalPlayer.petFlagChesterPet;
}