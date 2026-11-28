using System.Data;
using Microsoft.Data.SqlClient;

namespace CrazyUniverse.Core
{
    public class SqlWorldStorage : IWorldStorage
    {
        private readonly string connectionString;

        public SqlWorldStorage(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task EnsureDatabaseAsync(CancellationToken token = default)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);
            string dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            await using (SqlConnection masterConn = new SqlConnection(builder.ConnectionString))
            {
                await masterConn.OpenAsync(token);
                string createDbSql = "IF DB_ID(@db) IS NULL EXEC('CREATE DATABASE [' + @db + ']');";
                await using (SqlCommand cmd = new SqlCommand(createDbSql, masterConn))
                {
                    cmd.Parameters.Add("@db", SqlDbType.NVarChar, 128).Value = dbName;
                    await cmd.ExecuteNonQueryAsync(token);
                }
            }

            await using (SqlConnection conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync(token);
                string tablesSql = @"
IF OBJECT_ID('dbo.RobotGroups', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RobotGroups
    (
        Id int IDENTITY(1,1) PRIMARY KEY,
        Name nvarchar(50) NOT NULL UNIQUE
    );
END;

IF OBJECT_ID('dbo.Robots', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Robots
    (
        Id uniqueidentifier PRIMARY KEY,
        Name nvarchar(30) NOT NULL,
        Type nvarchar(50) NOT NULL,
        Battery int NOT NULL CHECK (Battery >= 0 AND Battery <= 100),
        Reactions int NOT NULL CHECK (Reactions >= 0),
        GroupId int NOT NULL FOREIGN KEY REFERENCES dbo.RobotGroups(Id)
    );
END;";
                await using (SqlCommand cmd = new SqlCommand(tablesSql, conn))
                {
                    await cmd.ExecuteNonQueryAsync(token);
                }
            }
        }

        public async Task SaveAsync(WorldDto world, string path, CancellationToken token = default)
        {
            WorldValidator.Validate(world);
            await EnsureDatabaseAsync(token);

            await using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync(token);
            await using SqlTransaction tx = (SqlTransaction)await conn.BeginTransactionAsync(token);

            try
            {
                await using (SqlCommand deleteRobots = new SqlCommand("DELETE FROM dbo.Robots;", conn, tx))
                {
                    await deleteRobots.ExecuteNonQueryAsync(token);
                }

                await using (SqlCommand deleteGroups = new SqlCommand("DELETE FROM dbo.RobotGroups;", conn, tx))
                {
                    await deleteGroups.ExecuteNonQueryAsync(token);
                }

                Dictionary<string, int> groupIds = new Dictionary<string, int>();

                foreach (string groupName in world.Robots.Select(r => r.Group).Distinct())
                {
                    string insertGroup = "INSERT INTO dbo.RobotGroups (Name) OUTPUT INSERTED.Id VALUES (@name);";
                    await using SqlCommand cmd = new SqlCommand(insertGroup, conn, tx);
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = groupName;
                    int id = Convert.ToInt32(await cmd.ExecuteScalarAsync(token));
                    groupIds[groupName] = id;
                }

                foreach (RobotDto robot in world.Robots)
                {
                    string insertRobot = @"
INSERT INTO dbo.Robots (Id, Name, Type, Battery, Reactions, GroupId)
VALUES (@id, @name, @type, @battery, @reactions, @groupId);";

                    await using SqlCommand cmd = new SqlCommand(insertRobot, conn, tx);
                    cmd.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = robot.Id;
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 30).Value = robot.Name;
                    cmd.Parameters.Add("@type", SqlDbType.NVarChar, 50).Value = robot.Type;
                    cmd.Parameters.Add("@battery", SqlDbType.Int).Value = robot.Battery;
                    cmd.Parameters.Add("@reactions", SqlDbType.Int).Value = robot.Reactions;
                    cmd.Parameters.Add("@groupId", SqlDbType.Int).Value = groupIds[robot.Group];
                    await cmd.ExecuteNonQueryAsync(token);
                }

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
            await EnsureDatabaseAsync(token);

            WorldDto world = new WorldDto();

            await using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync(token);

            string sql = @"
SELECT r.Id, r.Name, r.Type, r.Battery, r.Reactions, g.Name
FROM dbo.Robots r
INNER JOIN dbo.RobotGroups g ON r.GroupId = g.Id;";

            await using SqlCommand cmd = new SqlCommand(sql, conn);
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync(token);

            while (await reader.ReadAsync(token))
            {
                world.Robots.Add(new RobotDto
                {
                    Id = reader.GetGuid(0),
                    Name = reader.GetString(1),
                    Type = reader.GetString(2),
                    Battery = reader.GetInt32(3),
                    Reactions = reader.GetInt32(4),
                    Group = reader.GetString(5)
                });
            }

            WorldValidator.Validate(world);
            return world;
        }
    }
}