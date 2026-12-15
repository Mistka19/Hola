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
        // Пользователь попросил вернуться назад
        public event EventHandler? BackRequested;

        // Пользователь выбрал букву
        public event EventHandler<LetterSelectedEventArgs>? LetterSelected;
        public AlphabetView(IReadOnlyList<AlphabetLetter> letters)
        {
            InitializeComponent();
            AlphabetItems.ItemsSource = letters;
        }

       private void LetterCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border card)
                return;

            if (card.DataContext is not AlphabetLetter letter)
                return;

            LetterSelected?.Invoke(
                this,
                new LetterSelectedEventArgs(letter));
        }

        // Аргументы события выбора буквы
        public class LetterSelectedEventArgs : EventArgs
        {
            public AlphabetLetter Letter { get; }

            public LetterSelectedEventArgs(AlphabetLetter letter)
            {
                Letter = letter;
            }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
