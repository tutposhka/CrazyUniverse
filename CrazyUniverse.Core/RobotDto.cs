using System.Xml.Serialization;

namespace CrazyUniverse.Core
{
    public class RobotDto
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = "";
        public string Name { get; set; } = "";
        public int Battery { get; set; }
        public int Reactions { get; set; }
        public string Group { get; set; } = "";
    }

    [XmlRoot("World")]
    public class WorldDto
    {
        [XmlArray("Robots")]
        [XmlArrayItem("Robot")]
        public List<RobotDto> Robots { get; set; } = new List<RobotDto>();
    }
}