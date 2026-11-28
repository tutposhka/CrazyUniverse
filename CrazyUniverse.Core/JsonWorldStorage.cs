using System.Text;
using System.Text.Json;

namespace CrazyUniverse.Core
{
    public class JsonWorldStorage : IWorldStorage
    {
        private readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public async Task SaveAsync(WorldDto world, string path, CancellationToken token = default)
        {
            WorldValidator.Validate(world);
            string json = JsonSerializer.Serialize(world, options);
            await File.WriteAllTextAsync(path, json, Encoding.UTF8, token);
        }

        public async Task<WorldDto> LoadAsync(string path, CancellationToken token = default)
        {
            string json = await File.ReadAllTextAsync(path, token);
            WorldDto? world = JsonSerializer.Deserialize<WorldDto>(json, options);
            WorldValidator.Validate(world);
            return world!;
        }
    }
}