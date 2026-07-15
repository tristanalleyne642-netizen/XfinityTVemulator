using System.Windows;
using XfinityTVEmulator.Views;

namespace XfinityTVEmulator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Content = new LoginView();
        }
    }
}