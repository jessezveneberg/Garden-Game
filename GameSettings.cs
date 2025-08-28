using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace GardenGame
{
    public class GameSettings : INotifyPropertyChanged
    {
        // Константи для обмежень
        private const int MAX_PAIRS = 12;
        private const int MIN_PAIRS = 4;
        private const int MIN_ROWS_COLS = 2;
        private const int MAX_ROWS_COLS = 6;
        private const int DEFAULT_PAIRS = 8;

        // Поля налаштувань
        private int _initialTime = 60;
        private int _timeDecreasePerLevel = 5;
        private int _pointsPerPair = 10;
        private int _timeBonusMultiplier = 2;
        private int _pairsToCompleteLevel = DEFAULT_PAIRS;
        private bool _soundEnabled = true;
        private int _boardRows = 4;
        private int _boardColumns = 4;
        private string _errorMessage;

        // Події
        public event EventHandler SettingsChanged;
        public event PropertyChangedEventHandler PropertyChanged;

        // Властивості
        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetField(ref _errorMessage, value);
        }

        // Налаштування таймера
        public int InitialTime
        {
            get => _initialTime;
            set
            {
                if (value < 30)
                {
                    ErrorMessage = "Мінімальний час - 30 секунд";
                    value = 30;
                }
                else
                {
                    ErrorMessage = null;
                }

                if (SetField(ref _initialTime, value))
                {
                    OnSettingsChanged();
                }
            }
        }

        public int TimeDecreasePerLevel
        {
            get => _timeDecreasePerLevel;
            set
            {
                value = ClampValue(value, 1, 10);
                if (SetField(ref _timeDecreasePerLevel, value))
                {
                    OnSettingsChanged();
                }
            }
        }

        // Налаштування балів
        public int PointsPerPair
        {
            get => _pointsPerPair;
            set
            {
                if (value < 1)
                {
                    ErrorMessage = "Мінімальна кількість балів - 1";
                    value = 1;
                }
                else
                {
                    ErrorMessage = null;
                }

                if (SetField(ref _pointsPerPair, value))
                {
                    OnSettingsChanged();
                }
            }
        }

        public int TimeBonusMultiplier
        {
            get => _timeBonusMultiplier;
            set
            {
                if (value < 1)
                {
                    ErrorMessage = "Мінімальний множник - 1";
                    value = 1;
                }
                else
                {
                    ErrorMessage = null;
                }

                if (SetField(ref _timeBonusMultiplier, value))
                {
                    OnSettingsChanged();
                }
            }
        }

        // Налаштування ігрового поля
        public int PairsToCompleteLevel
        {
            get => _pairsToCompleteLevel;
            set
            {
                if (value < MIN_PAIRS)
                {
                    ErrorMessage = $"Мінімальна кількість пар - {MIN_PAIRS}";
                    value = MIN_PAIRS;
                }
                else if (value > MAX_PAIRS)
                {
                    ErrorMessage = $"Максимальна кількість пар - {MAX_PAIRS}";
                    value = MAX_PAIRS;
                }
                else
                {
                    ErrorMessage = null;
                }

                if (SetField(ref _pairsToCompleteLevel, value))
                {
                    CalculateGridSize();
                    OnSettingsChanged();
                }
            }
        }

        public bool SoundEnabled
        {
            get => _soundEnabled;
            set => SetField(ref _soundEnabled, value);
        }

        public int BoardRows
        {
            get => _boardRows;
            set => SetField(ref _boardRows, ClampValue(value, MIN_ROWS_COLS, MAX_ROWS_COLS));
        }

        public int BoardColumns
        {
            get => _boardColumns;
            set => SetField(ref _boardColumns, ClampValue(value, MIN_ROWS_COLS, MAX_ROWS_COLS));
        }

        // Методи
        public void CalculateGridSize()
        {
            int totalCards = _pairsToCompleteLevel * 2;

            // Базовий розрахунок
            int cols = (int)Math.Ceiling(Math.Sqrt(totalCards));
            int rows = (int)Math.Ceiling((double)totalCards / cols);

            // Оптимізація для кращого відображення
            if (rows > cols + 1)
            {
                cols = (int)Math.Ceiling(Math.Sqrt(totalCards));
                rows = (int)Math.Ceiling((double)totalCards / cols);
            }

            // Встановлення значень з перевіркою змін
            BoardRows = rows;
            BoardColumns = cols;
        }

        public bool ValidateSettings()
        {
            if (_initialTime < 30)
            {
                ErrorMessage = "Мінімальний час - 30 секунд";
                return false;
            }

            if (_pairsToCompleteLevel < MIN_PAIRS || _pairsToCompleteLevel > MAX_PAIRS)
            {
                ErrorMessage = $"Кількість пар має бути від {MIN_PAIRS} до {MAX_PAIRS}";
                return false;
            }

            ErrorMessage = null;
            return true;
        }

        protected virtual void OnSettingsChanged()
        {
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }

        // Допоміжні методи
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private int ClampValue(int value, int min, int max)
        {
            return value < min ? min : (value > max ? max : value);
        }
    }
}