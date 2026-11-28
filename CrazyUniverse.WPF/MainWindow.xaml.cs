using System.Windows;
using CrazyUniverse.WPF.ViewModels;
using Microsoft.Win32;

namespace CrazyUniverse.WPF
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel viewModel;

        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            DataContext = viewModel;
        }

        private void Simulations_Click(object sender, RoutedEventArgs e)
        {
            SimulationWindow window = new SimulationWindow(viewModel.GetAllRobots());
            window.Owner = this;
            window.ShowDialog();
        }

        private async void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|XML files (*.xml)|*.xml",
                AddExtension = true,
                OverwritePrompt = true
            };

            if (dialog.ShowDialog(this) == true)
            {
                await viewModel.SaveToFileAsync(dialog.FileName);
            }
        }

        private async void LoadFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "JSON and XML (*.json;*.xml)|*.json;*.xml|All files (*.*)|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) == true)
            {
                await viewModel.LoadFromFileAsync(dialog.FileName);
            }
        }

        private async void SaveDb_Click(object sender, RoutedEventArgs e)
        {
            await viewModel.SaveToDbAsync();
        }

        private async void LoadDb_Click(object sender, RoutedEventArgs e)
        {
            await viewModel.LoadFromDbAsync();
        }
    }
}