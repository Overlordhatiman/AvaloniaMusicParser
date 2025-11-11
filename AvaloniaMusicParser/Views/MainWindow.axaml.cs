using Avalonia.Controls;
using AvaloniaMusicParser.ViewModels;

namespace AvaloniaMusicParser.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }

        private void Image_ActualThemeVariantChanged(object? sender, System.EventArgs e)
        {
        }
    }
}