using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DashbODK.Models;

namespace DashbODK.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private Biome? _selectedBiome;
        private Asset? _selectedAsset;

        public ObservableCollection<Biome> Biomes { get; set; }

        public Biome? SelectedBiome
        {
            get => _selectedBiome;
            set
            {
                _selectedBiome = value;
                OnPropertyChanged();
                SelectedAsset = null;
            }
        }

        public Asset? SelectedAsset
        {
            get => _selectedAsset;
            set
            {
                _selectedAsset = value;
                OnPropertyChanged();
                if (value != null)
                {
                    LoadAssetInViewport(value);
                }
            }
        }

        public ICommand SelectBiomeCommand { get; }

        public MainViewModel()
        {
            Biomes = new ObservableCollection<Biome>();
            SelectBiomeCommand = new RelayCommand<Biome>(SelectBiome);
            InitializeBiomes();
        }

        private void SelectBiome(Biome? biome)
        {
            if (biome != null)
            {
                SelectedBiome = biome;
            }
        }

        private void InitializeBiomes()
        {
            // Biome Generator Biomes
            var biomeBiome = new Biome("BIOME GENERATOR", 
                "Randomized, algorithmic biome with dynamic vegetation and even horizon.");
            Biomes.Add(biomeBiome);

            var sulfuricBiome = new Biome("SULFURIC BIOME", 
                "Volcanic sulfur pools and toxic plant life arising from rusted terrain.");
            Biomes.Add(sulfuricBiome);

            var swampBiome = new Biome("SWAMP BIOME", 
                "Murky swamps with fireflies, wooden platforms, glowdrop structures, and ponds.");
            Biomes.Add(swampBiome);

            var thornwoodBiome = new Biome("THORNWOOD BIOME", 
                "Ominous fungal wasteland with fantasy trees, barren materials, and mysterious structures.");
            Biomes.Add(thornwoodBiome);

            var veldomBiome = new Biome("VELDOM BIOME", 
                "Alien hedge garden world with iridescently vegetation and geometric growth.");
            Biomes.Add(veldomBiome);

            var wastesBiome = new Biome("WASTES BIOME", 
                "Arid, red wastelands containing alien skeletal structures, radiotoxic, and desolation.");
            Biomes.Add(wastesBiome);

            // Molten Biome mit Assets
            var moltenBiome = new Biome("MOLTEN BIOME", 
                "Volcanic lava pools and rock formations.");
            moltenBiome.Assets.Add(new Asset("Lava Rock 01", "Assets/Molten/LavaRock01.glb", AssetType.StaticMesh));
            moltenBiome.Assets.Add(new Asset("Lava Rock 02", "Assets/Molten/LavaRock02.glb", AssetType.StaticMesh));
            moltenBiome.Assets.Add(new Asset("Volcanic Crystal", "Assets/Molten/VolcanicCrystal.glb", AssetType.StaticMesh));
            moltenBiome.Assets.Add(new Asset("Molten Ground", "Assets/Molten/MoltenGround.glb", AssetType.Environment));
            moltenBiome.Assets.Add(new Asset("Lava Flow", "Assets/Molten/LavaFlow.glb", AssetType.Environment));
            Biomes.Add(moltenBiome);
        }

        private void LoadAssetInViewport(Asset asset)
        {
            // TODO: 3D GLB-Datei laden
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Func<T?, bool>? _canExecute;

        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute((T?)parameter);
        }

        public void Execute(object? parameter)
        {
            _execute((T?)parameter);
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
