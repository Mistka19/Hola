using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace _Hola_
{
    public partial class AlphabetView : UserControl
    {
        public event EventHandler? BackRequested;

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

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        public class LetterSelectedEventArgs : EventArgs
        {
            public AlphabetLetter Letter { get; }

            public LetterSelectedEventArgs(AlphabetLetter letter)
            {
                Letter = letter;
            }
        }
    }
}