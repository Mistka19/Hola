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
    /// Логика взаимодействия для PhrasesView.xaml
    /// </summary>
    public partial class PhrasesView : UserControl
    {
        public event EventHandler? BackRequested;
        public event EventHandler<PhraseSelectedEventArgs>? PhraseSelected;
        private PhraseStorage storage;
        private List<PhraseItem> allPhrase;
        public PhrasesView(PhraseStorage storage)
        {
            InitializeComponent();
            this.storage = storage;
            allPhrase = storage.Phrases.ToList();
            CategoryComboBox.Items.Add("Все категории");
            var categories = allPhrase
           .Select(word => word.Category)
           .Distinct()
           .OrderBy(category => category);

            foreach (var category in categories)
            {
                CategoryComboBox.Items.Add(category);
            }

            CategoryComboBox.SelectedIndex = 0;
        }

        public class PhraseSelectedEventArgs : EventArgs
        {
            public PhraseItem Phrase { get; }

            public PhraseSelectedEventArgs(PhraseItem phrase)
            {
                Phrase = phrase;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (allPhrase == null)
                return;

            string? selectedCategory =
                CategoryComboBox.SelectedItem?.ToString();

            if (selectedCategory == "Все категории")
            {
                PhrasesItems.ItemsSource = allPhrase;
            }
            else
            {
                var filteredWords = allPhrase
                    .Where(word => word.Category == selectedCategory)
                    .ToList();

                PhrasesItems.ItemsSource = filteredWords;
            }
        }

        private void AddPhraseButton_Click(object sender, RoutedEventArgs e)
        {
            NewPhraseAdd newPhraseAdd = new NewPhraseAdd(allPhrase);
            if (newPhraseAdd.ShowDialog() == true && newPhraseAdd.AddedPhrase != null)
            {
                storage.Add(newPhraseAdd.AddedPhrase);
                allPhrase.Add(newPhraseAdd.AddedPhrase);
            }
        }

        private void PhraseCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border card)
                return;

            if (card.DataContext is not PhraseItem phrase)
                return;

            PhraseSelected?.Invoke(this, new PhraseSelectedEventArgs(phrase));
        }
    }
}
