namespace CrazyUniverse.Core
{
    public class GuardBot : Robot, IScan
    {
        public GuardBot(string name, int battery) : base(name, battery)
        {
        }

        public GuardBot(Guid id, string name, int battery, int reactions)
            : base(id, name, battery, reactions)
        {
        }

        public string Scan()
        {
            if (Battery < 5)
            {
                return Name + " has not enough battery";
            }

            UseBattery(5);
            return Name + " is scanning for enemies";
        }

        public override string CrazyAction()
        {
            if (Battery < 10)
            {
                return Name + " has not enough battery";
            }

            UseBattery(10);

            if (Battery < 20)
            {
                return FinishAction(Name + " is scared and runs away");
            }

            return FinishAction(
                Name + " is fighting an invisible enemy");
        }

        protected override string ReactToAction(Robot other)
        {
            return Name + " sounds an alarm because of " + other.Name;
        }
    }
}