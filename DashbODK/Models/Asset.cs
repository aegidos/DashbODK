namespace DashbODK.Models
{
    public enum AssetType
    {
        StaticMesh,
        Environment
    }

    public class Asset
    {
        public string Name { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public AssetType Type { get; set; }

        public Asset(string name, string filePath, AssetType type)
        {
            Name = name;
            FilePath = filePath;
            Type = type;
        }
    }
}
