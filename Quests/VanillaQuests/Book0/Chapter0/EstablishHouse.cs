using System.Linq;

namespace QuestBooks.Quests.VanillaQuests.Book0.Chapter0;

public class EstablishHouse : VanillaQuest
{
    public override bool CheckCompletion() => Main.npc.Any(n =>
        n.active &&
        n.townNPC &&
        WorldGen.TownManager.HasRoom(n.type, out _));
}
