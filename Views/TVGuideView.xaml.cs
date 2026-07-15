using System.Windows;
using System.Windows.Controls;
using XfinityTVEmulator.Services;
using XfinityTVEmulator.Models;

namespace XfinityTVEmulator.Views
{
    public partial class TVGuideView : UserControl
    {
        private XfinityService _xfinityService;

        public TVGuideView()
        {
            InitializeComponent();
            _xfinityService = new XfinityService();
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTVGuide();
        }

        private async Task LoadTVGuide()
        {
            try
            {
                var channels = await _xfinityService.GetChannelsAsync();

                foreach (var channel in channels)
                {
                    var channelBlock = CreateChannelBlock(channel);
                    ChannelPanel.Children.Add(channelBlock);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading TV guide: {ex.Message}");
            }
        }

        private Border CreateChannelBlock(Channel channel)
        {
            var border = new Border
            {
                Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(42, 42, 42)),
                BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 168, 225)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(15),
                CornerRadius = new CornerRadius(5),
                Height = 100
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var channelNumber = new TextBlock
            {
                Text = channel.Number.ToString(),
                FontSize = 20,
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 168, 225)),
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 20, 0)
            };
            Grid.SetColumn(channelNumber, 0);
            grid.Children.Add(channelNumber);

            var stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            stack.Children.Add(new TextBlock { Text = channel.Name, FontSize = 16, Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 255, 255)), FontWeight = FontWeights.Bold });
            stack.Children.Add(new TextBlock { Text = channel.CurrentProgram, FontSize = 12, Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(200, 200, 200)) });

            Grid.SetColumn(stack, 1);
            grid.Children.Add(stack);

            border.Child = grid;
            return border;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.MainFrame.Content = new LoginView();
        }
    }
}