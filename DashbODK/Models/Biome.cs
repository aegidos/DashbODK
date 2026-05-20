using System.Collections.ObjectModel;

namespace DashbODK.Models
{
    public class Biome
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ThumbnailPath { get; set; } = string.Empty;
        public ObservableCollection<Asset> Assets { get; set; } = new();

        public Biome(string name, string description = "")
        {
            Name = name;
            Description = description;
        }
    }
}
