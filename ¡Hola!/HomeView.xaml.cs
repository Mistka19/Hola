using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace _Hola_
{
    /// <summary>
    /// Логика взаимодействия для HomeView.xaml
    /// </summary>
    public partial class HomeView : UserControl
    {
        // событие, которое поднимит "хост"
        public event EventHandler<LevelSelectedEventArgs>? LevelSelected;
        public HomeView(IReadOnlyList<LearningLevel> levels)
        {
            InitializeComponent();
            LevelsItems.ItemsSource = levels;
        }
        private void LevelButton_Click(object sender, RoutedEventArgs e)
        {
            {
                if (sender is not Button button)
                    return;

                if (button.DataContext is not LearningLevel level)
                    return;

                LevelSelected?.Invoke(this, new LevelSelectedEventArgs(level.Number));
            }
        }
        public class LevelSelectedEventArgs : EventArgs
        {
            public int LevelNumber { get; }
            public LevelSelectedEventArgs(int levelNumber)
            {
                LevelNumber = levelNumber;
            }
        }
    }
}
