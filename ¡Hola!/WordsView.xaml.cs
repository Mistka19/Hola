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
        private WordStorage storage;
        private List<WordItem> allWords;

        public WordsView(WordStorage storage)
        {
            InitializeComponent();
            this.storage = storage;
            allWords = storage.Words.ToList();
            CategoryComboBox.Items.Add("Все категории");
            var categories = allWords
           .Select(word => word.Category)
           .Distinct()
           .OrderBy(category => category);

            foreach (var category in categories)
            {
                CategoryComboBox.Items.Add(category);
            }

            CategoryComboBox.SelectedIndex = 0;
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
            if (allWords == null)
                return;

            string? selectedCategory =
                CategoryComboBox.SelectedItem?.ToString();

            if (selectedCategory == "Все категории")
            {
                WordsItems.ItemsSource = allWords;
            }
            else
            {
                var filteredWords = allWords
                    .Where(word => word.Category == selectedCategory)
                    .ToList();

                WordsItems.ItemsSource = filteredWords;
            }
        }

        private void AddWordButton_Click(object sender, RoutedEventArgs e)
        {
            NewWordAdd newWordAdd = new NewWordAdd(allWords);
            if (newWordAdd.ShowDialog() == true && newWordAdd.AddedWord != null)
            {
                storage.AddWord(newWordAdd.AddedWord);
                allWords.Add(newWordAdd.AddedWord);
                // обновляем категории — вдруг added слово с новой категорией
                CategoryComboBox.Items.Clear();
                CategoryComboBox.Items.Add("Все категории");
                foreach (var category in allWords.Select(w => w.Category).Distinct().OrderBy(c => c))
                    CategoryComboBox.Items.Add(category);
                CategoryComboBox.SelectedIndex = 0;
            }
        }
    }
}
