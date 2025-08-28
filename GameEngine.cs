using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace GardenGame
{
    public class GameEngine
    {
        // Элементы интерфейса
        private readonly ItemsControl _gameBoard;
        private readonly TextBlock _scoreText;
        private readonly TextBlock _levelText;
        private readonly TextBlock _pairsText;
        private readonly TextBlock _timerText;
        private readonly GameSettings _settings;

        // Состояние игры
        private GameItem _firstSelected;
        private GameItem _secondSelected;
        private int _score;
        private int _level = 1;
        private int _foundPairs;
        private List<GameItem> _gameItems;
        private DispatcherTimer _gameTimer;
        private int _timeLeft;
        private bool _isPaused;
        private readonly Random _random = new Random();
        private bool _isProcessing;

        public bool IsPaused => _isPaused;

        public GameEngine(ItemsControl gameBoard, TextBlock scoreText, TextBlock levelText,
                     TextBlock pairsText, TextBlock timerText, GameSettings settings)
        {
            _gameBoard = gameBoard;
            _scoreText = scoreText;
            _levelText = levelText;
            _pairsText = pairsText;
            _timerText = timerText;
            _settings = settings;

            // Подписываемся на изменения настроек
            _settings.SettingsChanged += Settings_OnSettingsChanged;
        }

        private void Settings_OnSettingsChanged(object sender, EventArgs e)
        {
            // Обновляем игровое поле при изменении настроек
            UpdateGameBoard();
        }
        private void UpdateGameBoard()
        {
            // Сохраняем текущее состояние таймера
            bool wasRunning = _gameTimer?.IsEnabled ?? false;
            _gameTimer?.Stop();

            // Пересоздаем игровое поле
            CreateGameBoard();

            // Возобновляем таймер, если он был активен
            if (wasRunning)
            {
                _gameTimer.Start();
            }
        }
        public void InitializeGame()
        {
            _score = 0;
            _level = 1;
            _foundPairs = 0;
            _timeLeft = _settings.InitialTime;

            UpdateUI();
            SetupTimer();
            CreateGameBoard();
        }

        private void SetupTimer()
        {
            _gameTimer?.Stop();
            _gameTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _gameTimer.Tick += GameTimer_Tick;
            _gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (_isPaused) return;

            _timeLeft--;
            _timerText.Text = _timeLeft.ToString();

            if (_timeLeft <= 0)
            {
                _gameTimer.Stop();
                MessageBox.Show($"Час вийшов! Ваш рахунок: {_score}");
                InitializeGame();
            }
        }


        private void CreateGameBoard()
        {
            // Убрали параметр из вызова, так как метод теперь использует внутреннее состояние _settings
            _settings.CalculateGridSize();

            var plantTypes = GetPlantTypes();
            var selectedTypes = plantTypes
                .OrderBy(x => _random.Next())
                .Take(_settings.PairsToCompleteLevel)
                .ToList();

            _gameItems = GenerateGameItems(selectedTypes);
            _gameBoard.ItemsSource = _gameItems;
            _gameBoard.Items.Refresh();
        }
        private List<GameItem> GenerateGameItems(IReadOnlyList<PlantType> plantTypes)
        {
            var pairs = new List<GameItem>();

            // Создаем пары карточек
            for (int i = 0; i < plantTypes.Count; i++)
            {
                var type = plantTypes[i];
                pairs.Add(CreateGameItem(type, i));
                pairs.Add(CreateGameItem(type, i));
            }

            // Перемешиваем карточки
            return pairs.OrderBy(x => _random.Next()).ToList();
        }

        private GameItem CreateGameItem(PlantType type, int id)
        {
            return new GameItem
            {
                Name = type.Name,
                Color = type.Color,
                Description = type.Description,
                Id = id,
                BorderColor = Brushes.Transparent
            };
        }

        private List<PlantType> GetPlantTypes()
        {
            return new List<PlantType>
            {
                new PlantType("🌻", Brushes.Gold, "Соняшник"),
                new PlantType("🌹", Brushes.Crimson, "Троянда"),
                new PlantType("🌳", Brushes.ForestGreen, "Дерево"),
                new PlantType("🍎", Brushes.Red, "Яблуко"),
                new PlantType("🍒", Brushes.DarkRed, "Вишня"),
                new PlantType("🍓", Brushes.DeepPink, "Полуниця"),
                new PlantType("🍐", Brushes.LightGreen, "Груша"),
                new PlantType("🍋", Brushes.Yellow, "Лимон"),
                new PlantType("🌷", Brushes.Pink, "Тюльпан"),
                new PlantType("🌲", Brushes.DarkGreen, "Ялинка"),
                new PlantType("🍊", Brushes.Orange, "Апельсин"),
                new PlantType("🍉", Brushes.DarkRed, "Кавун")
            };
        }

        public void HandleItemClick(GameItem item)
        {
            if (_isPaused || _isProcessing || item.IsMatched || item.IsVisible || _firstSelected == item)
                return;

            item.IsVisible = true;
            _gameBoard.Items.Refresh();

            if (_firstSelected == null)
            {
                _firstSelected = item;
                return;
            }

            ProcessSecondItem(item);
        }

        private void ProcessSecondItem(GameItem item)
        {
            _secondSelected = item;
            _isProcessing = true;

            if (_firstSelected.Id == _secondSelected.Id)
                HandleMatchFound();
            else
                HandleNoMatch();
        }

        private void HandleMatchFound()
        {
            MarkPairAsMatched();
            UpdateScore();
            CheckLevelCompletion();
            ResetSelection();
        }

        private void MarkPairAsMatched()
        {
            _firstSelected.IsMatched = true;
            _secondSelected.IsMatched = true;
            _firstSelected.BorderColor = Brushes.Lime;
            _secondSelected.BorderColor = Brushes.Lime;
            _firstSelected.BorderThickness = 3;
            _secondSelected.BorderThickness = 3;
        }

        private void UpdateScore()
        {
            _score += _settings.PointsPerPair * _level;
            _foundPairs++;
            UpdateUI();
        }

        private void CheckLevelCompletion()
        {
            if (_foundPairs >= _settings.PairsToCompleteLevel)
            {
                CompleteLevel();
            }
        }

        private void CompleteLevel()
        {
            _gameTimer.Stop();
            _score += _timeLeft * _settings.TimeBonusMultiplier;
            MessageBox.Show($"Рівень {_level} завершено! Рахунок: {_score}");

            _level++;
            _timeLeft = Math.Max(30, _settings.InitialTime - (_level * _settings.TimeDecreasePerLevel));
            _foundPairs = 0;

            UpdateUI();
            _gameTimer.Start();
            CreateGameBoard();
        }

        private void HandleNoMatch()
        {
            var timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(800)
            };
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                _firstSelected.IsVisible = false;
                _secondSelected.IsVisible = false;
                ResetSelection();
                _gameBoard.Items.Refresh();
            };
            timer.Start();
        }

        private void ResetSelection()
        {
            _firstSelected = null;
            _secondSelected = null;
            _isProcessing = false;
        }

        public void TogglePause()
        {
            _isPaused = !_isPaused;
            if (_isPaused) _gameTimer.Stop();
            else _gameTimer.Start();
        }

        public void RestartGame()
        {
            _gameTimer?.Stop();
            InitializeGame();
        }

        public void UpdateSettings(GameSettings settings)
        {
            _settings.InitialTime = settings.InitialTime;
            _settings.TimeDecreasePerLevel = settings.TimeDecreasePerLevel;
            _settings.PointsPerPair = settings.PointsPerPair;
            _settings.TimeBonusMultiplier = settings.TimeBonusMultiplier;
            _settings.PairsToCompleteLevel = settings.PairsToCompleteLevel;
            _settings.SoundEnabled = settings.SoundEnabled;

            // Обновляем игровое поле при изменении настроек
            UpdateGameBoard();
        }

        private void UpdateUI()
        {
            _scoreText.Text = _score.ToString();
            _levelText.Text = _level.ToString();
            _pairsText.Text = $"{_foundPairs}/{_settings.PairsToCompleteLevel}";
            _timerText.Text = _timeLeft.ToString();
        }
    }

   
}