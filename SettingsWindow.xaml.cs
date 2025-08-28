using System.Windows;
using System.ComponentModel;

namespace GardenGame
{
    public partial class SettingsWindow : Window
    {
        public GameSettings Settings { get; }

        public SettingsWindow(GameSettings settings)
        {
            InitializeComponent();
            Settings = settings;
            DataContext = Settings;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate before saving (simple validation example)Exception: Не удается найти ресурс с именем "ErrorConverter". Имена ресурсов определяются 
            if (IsValid())
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show(
                    "Будь ласка, виправте помилки в налаштуваннях перед збереженням.",
                    "Помилка валідації",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool IsValid()
        {
            // Implement your validation logic here
            // For example:
            return Settings.InitialTime > 0 &&
                   Settings.PairsToCompleteLevel >= 4 &&
                   Settings.PairsToCompleteLevel <= 12;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}