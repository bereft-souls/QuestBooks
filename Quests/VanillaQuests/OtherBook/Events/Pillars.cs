namespace QuestBooks.Quests.VanillaQuests.OtherBook.Events;

public class DefeatAllPillars : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowers;
}

public class DefeatSolarPillar : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowerSolar;
}

public class DefeatVortexPillar : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowerVortex;
}

public class DefeatNebulaPillar : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowerNebula;
}

public class DefeatStardustPillar : VanillaQuest
{
    public override bool CheckCompletion() => NPC.downedTowerStardust;
}