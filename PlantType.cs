using System.Windows.Media;

namespace GardenGame
{
    public class PlantType
    {
        public string Name { get; }
        public Brush Color { get; }
        public string Description { get; }

        public PlantType(string name, Brush color, string description)
        {
            Name = name;
            Color = color;
            Description = description;
        }
    }
}