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
using System.Windows.Shapes;

namespace _Hola_
{
    /// <summary>
    /// Логика взаимодействия для NewWordAdd.xaml
    /// </summary>
    public partial class NewPhraseAdd : Window
    {
        // новое слово наружу — его заберёт тот, кто открыл окно
        public PhraseItem? AddedPhrase { get; private set; }
        public NewPhraseAdd(IReadOnlyList<PhraseItem> phrases)
        {
            InitializeComponent();

            foreach (var category in phrases
                         .Select(w => w.Category)
                         .Distinct()
                         .OrderBy(c => c))
            {
                CategoryBox.Items.Add(category);
            }
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SpanishTextBox.Text))
            {
                MessageBox.Show("Заполни испанскую фразу.");
                return;
            }
            if (string.IsNullOrWhiteSpace(RussianTextBox.Text))
            {
                MessageBox.Show("Заполни русский перевод.");
                return;
            }
            if (string.IsNullOrWhiteSpace(ClueTextBox.Text))
            {
                MessageBox.Show("Заполни транскрипцию.");
                return;
            }
            if (CategoryBox.SelectedItem == null)
            {
                MessageBox.Show("Выбери категорию.");
                return;
            }

            AddedPhrase = new PhraseItem(
                SpanishTextBox.Text,
                RussianTextBox.Text,
                ClueTextBox.Text,
                CategoryBox.SelectedItem.ToString()!);
            DialogResult = true;
            Close();
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
