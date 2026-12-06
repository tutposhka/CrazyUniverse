namespace CrazyUniverse.Core
{
    public record RobotStatus(int Battery, int Reactions)
    {
        public static RobotStatus Create(int battery, int reactions)
        {
            if (battery < 0 || battery > 100)
            {
                throw new ArgumentException("Battery must be 0-100");
            }

            if (reactions < 0)
            {
                throw new ArgumentException("Reactions cannot be negative");
            }

            return new RobotStatus(battery, reactions);
        }
    }
}