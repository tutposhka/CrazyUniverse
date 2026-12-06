using Microsoft.EntityFrameworkCore;

namespace CrazyUniverse.Core
{
    public class CrazyUniverseDbContext : DbContext
    {
        public CrazyUniverseDbContext(DbContextOptions<CrazyUniverseDbContext> options)
            : base(options)
        {
        }

        public DbSet<RobotGroupEntity> RobotGroups => Set<RobotGroupEntity>();
        public DbSet<RobotEntity> Robots => Set<RobotEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var group = modelBuilder.Entity<RobotGroupEntity>();
            group.ToTable("RobotGroups");
            group.HasKey(g => g.Id);
            group.Property(g => g.Name).HasMaxLength(50).IsRequired();
            group.HasIndex(g => g.Name).IsUnique();

            group.HasMany(g => g.Robots)
                 .WithOne(r => r.Group)
                 .HasForeignKey(r => r.GroupId)
                 .OnDelete(DeleteBehavior.Cascade);

            var robot = modelBuilder.Entity<RobotEntity>();
            robot.ToTable("Robots");
            robot.HasKey(r => r.Id);
            robot.Property(r => r.Name).HasMaxLength(30).IsRequired();
            robot.Property(r => r.Battery).IsRequired();
            robot.Property(r => r.Reactions).IsRequired();

            robot.HasDiscriminator<string>("BotType")
                 .HasValue<CleanerBotEntity>("CleanerBot")
                 .HasValue<ExplorerBotEntity>("ExplorerBot")
                 .HasValue<RepairBotEntity>("RepairBot")
                 .HasValue<GuardBotEntity>("GuardBot")
                 .HasValue<MedicBotEntity>("MedicBot")
                 .HasValue<ChefBotEntity>("ChefBot")
                 .HasValue<DeliveryBotEntity>("DeliveryBot");
        }
    }
}