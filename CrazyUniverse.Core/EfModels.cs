namespace CrazyUniverse.Core
{
    public class RobotGroupEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<RobotEntity> Robots { get; set; } = new List<RobotEntity>();
    }

    public abstract class RobotEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public int Battery { get; set; }
        public int Reactions { get; set; }

        public int GroupId { get; set; }
        public RobotGroupEntity? Group { get; set; }
    }

    public class CleanerBotEntity : RobotEntity { }
    public class ExplorerBotEntity : RobotEntity { }
    public class RepairBotEntity : RobotEntity { }
    public class GuardBotEntity : RobotEntity { }
    public class MedicBotEntity : RobotEntity { }
    public class ChefBotEntity : RobotEntity { }
    public class DeliveryBotEntity : RobotEntity { }
}