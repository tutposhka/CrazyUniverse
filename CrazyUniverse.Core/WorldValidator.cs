namespace CrazyUniverse.Core
{
    public static class WorldValidator
    {
        private static readonly string[] AllowedTypes =
        {
            "CleanerBot",
            "ExplorerBot",
            "RepairBot",
            "GuardBot",
            "MedicBot",
            "ChefBot",
            "DeliveryBot"
        };

        public static void Validate(WorldDto? world)
        {
            if (world == null || world.Robots == null)
            {
                throw new InvalidDataException("World data is empty");
            }

            HashSet<Guid> ids = new HashSet<Guid>();

            foreach (RobotDto item in world.Robots)
            {
                if (item.Id == Guid.Empty)
                {
                    throw new InvalidDataException("Robot ID is missing");
                }

                if (!ids.Add(item.Id))
                {
                    throw new InvalidDataException("Duplicate robot ID");
                }

                if (string.IsNullOrWhiteSpace(item.Name) || item.Name.Trim().Length > 30)
                {
                    throw new InvalidDataException("Invalid robot name");
                }

                if (item.Battery < 0 || item.Battery > 100)
                {
                    throw new InvalidDataException("Invalid battery value");
                }

                if (item.Reactions < 0)
                {
                    throw new InvalidDataException("Invalid reactions count");
                }

                if (!AllowedTypes.Contains(item.Type))
                {
                    throw new InvalidDataException("Unknown robot type: " + item.Type);
                }

                if (string.IsNullOrWhiteSpace(item.Group))
                {
                    throw new InvalidDataException("Robot group is missing");
                }
            }
        }
    }
}