using System.ComponentModel;
using System.Windows.Media;

namespace GardenGame
{
    public class GameItem : INotifyPropertyChanged
    {
        private Brush _borderColor = Brushes.Transparent;
        private int _borderThickness = 1;
        private bool _isVisible;
        private bool _isMatched;

        public string Name { get; set; }
        public Brush Color { get; set; }
        public string Description { get; set; }
        public int Id { get; set; }

        public Brush BorderColor
        {
            get => _borderColor;
            set
            {
                if (_borderColor != value)
                {
                    _borderColor = value;
                    OnPropertyChanged(nameof(BorderColor));
                }
            }
        }

        public int BorderThickness
        {
            get => _borderThickness;
            set
            {
                if (_borderThickness != value)
                {
                    _borderThickness = value;
                    OnPropertyChanged(nameof(BorderThickness));
                }
            }
        }

        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible != value)
                {
                    _isVisible = value;
                    OnPropertyChanged(nameof(IsVisible));
                    OnPropertyChanged(nameof(Opacity));
                }
            }
        }

        public bool IsMatched
        {
            get => _isMatched;
            set
            {
                if (_isMatched != value)
                {
                    _isMatched = value;
                    OnPropertyChanged(nameof(IsMatched));
                    OnPropertyChanged(nameof(Opacity));
                }
            }
        }

        public double Opacity => IsMatched ? 1.0 : (IsVisible ? 1.0 : 0.3);

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}