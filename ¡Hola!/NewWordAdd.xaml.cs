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
    public partial class NewWordAdd : Window
    {
        // новое слово наружу — его заберёт тот, кто открыл окно
        public WordItem? AddedWord { get; private set; }
        public NewWordAdd(IReadOnlyList<WordItem> words)
        {
            InitializeComponent();

            foreach (var category in words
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
                MessageBox.Show("Заполни испанское слово.");
                return;
            }
            if (string.IsNullOrWhiteSpace(RussianTextBox.Text))
            {
                MessageBox.Show("Заполни русский перевод.");
                return;
            }
            if (string.IsNullOrWhiteSpace(TranscriptionTextBox.Text))
            {
                MessageBox.Show("Заполни транскрипцию.");
                return;
            }
            if (CategoryBox.SelectedItem == null)
            {
                MessageBox.Show("Выбери категорию.");
                return;
            }

            AddedWord = new WordItem(
                SpanishTextBox.Text,
                RussianTextBox.Text,
                TranscriptionTextBox.Text,
                CategoryBox.SelectedItem.ToString()!);
            DialogResult = true;
            Close();
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();   // окно закроется, AddedWord останется null
        }
    }
}
