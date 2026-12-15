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
    /// Логика взаимодействия для AlphabetView.xaml
    /// </summary>
    public partial class AlphabetView : UserControl
    {
        public AlphabetView()
        {
            InitializeComponent();
        }

        private void AlphabetButton_Click(object sender, RoutedEventArgs e)
        {
            LearningLevel level = levelManager.GetLevel(1);

            if (!level.IsUnlocked)
            {
                MessageBox.Show("Этот уровень пока закрыт.");
                return;
            }

            AlphabetLevel alphabetLevel = (AlphabetLevel)level;

            AlphabetItems.ItemsSource = alphabetLevel.Letters;

            HomeView.Visibility = Visibility.Collapsed;
            AlphabetView.Visibility = Visibility.Visible;
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AlphabetView.Visibility = Visibility.Collapsed;
            HomeView.Visibility = Visibility.Visible;
        }
    }
}
