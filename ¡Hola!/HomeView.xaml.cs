using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _Hola_
{
    /// <summary>
    /// Логика взаимодействия для HomeView.xaml
    /// </summary>
    public partial class HomeView : UserControl
    {
        // событие, которое поднимит "хост"
        public event EventHandler<LevelSelectedEventArgs> LevelSelected;
        public HomeView()
        {
            InitializeComponent();
        }
        private void LevelButton_Click(object sender, RoutedEventArgs e)
        {
            int levelNumber = int.Parse((string)((Button)sender).Content);
            LevelSelected?.Invoke(this, new LevelSelectedEventArgs(levelNumber));
        }
        public class LevelSelectedEventArgs : EventArgs
        {
            public int LevelNumber { get; }
            public LevelSelectedEventArgs(int levelNumber) => LevelNumber = levelNumber;
        }
    }
}
