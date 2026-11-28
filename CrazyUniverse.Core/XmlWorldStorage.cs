using System.Xml.Serialization;

namespace CrazyUniverse.Core
{
    public class XmlWorldStorage : IWorldStorage
    {
        public Task SaveAsync(WorldDto world, string path, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            WorldValidator.Validate(world);

            XmlSerializer serializer = new XmlSerializer(typeof(WorldDto));
            using (FileStream stream = File.Create(path))
            {
                serializer.Serialize(stream, world);
            }

            return Task.CompletedTask;
        }

        public Task<WorldDto> LoadAsync(string path, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();

            XmlSerializer serializer = new XmlSerializer(typeof(WorldDto));
            using (FileStream stream = File.OpenRead(path))
            {
                WorldDto? world = serializer.Deserialize(stream) as WorldDto;
                WorldValidator.Validate(world);
                return Task.FromResult(world!);
            }
        }
    }
}