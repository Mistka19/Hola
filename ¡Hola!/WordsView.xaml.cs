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
    /// Логика взаимодействия для WordsView.xaml
    /// </summary>
    public partial class WordsView : UserControl
    {
        public event EventHandler? BackRequested;

        // событие «выбрали слово» — на будущее, когда появится экран тренировки
        public event EventHandler<WordSelectedEventArgs>? WordSelected;

        public WordsView(IReadOnlyList<WordItem> words)
        {
            InitializeComponent();
            WordsItems.ItemsSource = words;
        }

        private void WordCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border card)
                return;

            if (card.DataContext is not WordItem word)
                return;

            WordSelected?.Invoke(this, new WordSelectedEventArgs(word));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        public class WordSelectedEventArgs : EventArgs
        {
            public WordItem Word { get; }

            public WordSelectedEventArgs(WordItem word)
            {
                Word = word;
            }
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void AddWordButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
