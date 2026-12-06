namespace CrazyUniverse.Core
{
    public static class RobotFactory
    {
        public static Robot CreateNew(string type, string name, int battery = 100)
        {
            return CreateFromDto(new RobotDto
            {
                Id = Guid.NewGuid(),
                Type = type,
                Name = name,
                Battery = battery,
                Reactions = 0
            });
        }

        public static Robot CreateFromDto(RobotDto dto)
        {
            return dto.Type switch
            {
                "CleanerBot" => new CleanerBot(dto.Id, dto.Name, dto.Battery, dto.Reactions),
                "ExplorerBot" => new ExplorerBot(dto.Id, dto.Name, dto.Battery, dto.Reactions),
                "RepairBot" => new RepairBot(dto.Id, dto.Name, dto.Battery, dto.Reactions),
                "GuardBot" => new GuardBot(dto.Id, dto.Name, dto.Battery, dto.Reactions),
                "MedicBot" => new MedicBot(dto.Id, dto.Name, dto.Battery, dto.Reactions),
                "ChefBot" => new ChefBot(dto.Id, dto.Name, dto.Battery, dto.Reactions),
                "DeliveryBot" => new DeliveryBot(dto.Id, dto.Name, dto.Battery, dto.Reactions),
                _ => throw new InvalidDataException("Unknown robot type: " + dto.Type)
            };
        }
    }
}