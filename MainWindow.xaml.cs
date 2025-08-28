using System.Windows;
using System.Windows.Controls;

namespace GardenGame
{
    public partial class MainWindow : Window
    {
        private readonly GameEngine _gameEngine;
        private readonly GameSettings _gameSettings;

        public MainWindow()
        {
            InitializeComponent();
            _gameSettings = new GameSettings();
            _gameEngine = new GameEngine(
                GameBoard,
                ScoreText,
                LevelText,
                PairsText,
                TimerText,
                _gameSettings);
            DataContext = _gameSettings;

            InitializeGame();

        }

        private void InitializeGame()
        {
            _gameEngine.InitializeGame();
        }

        private void Item_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var item = (GameItem)button.DataContext;
            _gameEngine.HandleItemClick(item);
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _gameEngine.TogglePause();
            PauseButton.Content = _gameEngine.IsPaused ? "Продовжити" : "Пауза";
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            _gameEngine.RestartGame();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow(_gameSettings);
            if (settingsWindow.ShowDialog() == true)
            {
                _gameEngine.UpdateSettings(_gameSettings);
                _gameEngine.RestartGame();
            }
        }
    }
}