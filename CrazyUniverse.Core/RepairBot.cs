namespace CrazyUniverse.Core
{
    public class RepairBot : Robot, IRepair
    {
        public RepairBot(string name, int battery) : base(name, battery)
        {
        }

        public RepairBot(Guid id, string name, int battery, int reactions)
            : base(id, name, battery, reactions)
        {
        }

        public string Repair(Robot robot)
        {
            if (Battery < 10)
            {
                return Name + " has not enough battery";
            }

            if (robot == this)
            {
                return Name + " cannot repair itself";
            }

            UseBattery(10);
            robot.AddBattery(30);

            return Name + " repaired " + robot.Name;
        }

        public override string CrazyAction()
        {
            if (Battery < 20)
            {
                return Name + " has not enough battery";
            }

            UseBattery(20);

            return FinishAction(
                Name + " tried to repair itself with a spoon");
        }

        protected override string ReactToAction(Robot other)
        {
            return Name + " prepares spare parts for " + other.Name;
        }
    }
}