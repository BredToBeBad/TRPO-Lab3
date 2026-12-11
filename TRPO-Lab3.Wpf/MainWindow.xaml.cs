
using System.Windows;
using TRPO_Lab3.Wpf.ViewModels;

namespace TRPO_Lab3.Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();
        }
    }
}
