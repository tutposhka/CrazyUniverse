using Microsoft.EntityFrameworkCore;

namespace CrazyUniverse.Core
{
    public class EfWorldStorage : IWorldStorage
    {
        private readonly IDbContextFactory<CrazyUniverseDbContext> factory;

        public EfWorldStorage(IDbContextFactory<CrazyUniverseDbContext> factory)
        {
            this.factory = factory;
        }

        public async Task SaveAsync(WorldDto world, string path, CancellationToken token = default)
        {
            WorldValidator.Validate(world);

            await using CrazyUniverseDbContext db = await factory.CreateDbContextAsync(token);
            await db.Database.MigrateAsync(token);

            await using var tx = await db.Database.BeginTransactionAsync(token);

            try
            {
                await db.Robots.ExecuteDeleteAsync(token);
                await db.RobotGroups.ExecuteDeleteAsync(token);

                Dictionary<string, RobotGroupEntity> groups = new Dictionary<string, RobotGroupEntity>();

                foreach (string groupName in world.Robots.Select(r => r.Group).Distinct())
                {
                    RobotGroupEntity groupEntity = new RobotGroupEntity
                    {
                        Name = groupName
                    };
                    db.RobotGroups.Add(groupEntity);
                    groups[groupName] = groupEntity;
                }

                await db.SaveChangesAsync(token);

                foreach (RobotDto dto in world.Robots)
                {
                    RobotEntity entity = CreateEntity(dto);
                    entity.GroupId = groups[dto.Group].Id;
                    db.Robots.Add(entity);
                }

                await db.SaveChangesAsync(token);
                await tx.CommitAsync(token);
            }
            catch
            {
                await tx.RollbackAsync(token);
                throw;
            }
        }

        public async Task<WorldDto> LoadAsync(string path, CancellationToken token = default)
        {
            await using CrazyUniverseDbContext db = await factory.CreateDbContextAsync(token);
            await db.Database.MigrateAsync(token);

            List<RobotEntity> entities = await db.Robots
                .AsNoTracking()
                .Include(r => r.Group)
                .ToListAsync(token);

            WorldDto world = new WorldDto();

            foreach (RobotEntity entity in entities)
            {
                world.Robots.Add(new RobotDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Type = GetBotTypeName(entity),
                    Battery = entity.Battery,
                    Reactions = entity.Reactions,
                    Group = entity.Group?.Name ?? "Default"
                });
            }

            WorldValidator.Validate(world);
            return world;
        }

        private static RobotEntity CreateEntity(RobotDto dto)
        {
            RobotEntity entity = dto.Type switch
            {
                "CleanerBot" => new CleanerBotEntity(),
                "ExplorerBot" => new ExplorerBotEntity(),
                "RepairBot" => new RepairBotEntity(),
                "GuardBot" => new GuardBotEntity(),
                "MedicBot" => new MedicBotEntity(),
                "ChefBot" => new ChefBotEntity(),
                "DeliveryBot" => new DeliveryBotEntity(),
                _ => throw new InvalidDataException("Unknown robot type: " + dto.Type)
            };

            entity.Id = dto.Id;
            entity.Name = dto.Name;
            entity.Battery = dto.Battery;
            entity.Reactions = dto.Reactions;
            return entity;
        }

        private static string GetBotTypeName(RobotEntity entity)
        {
            return entity switch
            {
                CleanerBotEntity => "CleanerBot",
                ExplorerBotEntity => "ExplorerBot",
                RepairBotEntity => "RepairBot",
                GuardBotEntity => "GuardBot",
                MedicBotEntity => "MedicBot",
                ChefBotEntity => "ChefBot",
                DeliveryBotEntity => "DeliveryBot",
                _ => throw new InvalidDataException("Unknown entity type")
            };
        }
    }
}