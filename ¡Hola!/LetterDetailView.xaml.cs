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
    /// Логика взаимодействия для LetterDetailView.xaml
    /// </summary>
    public partial class LetterDetailView : UserControl
    {
        public LetterDetailView()
        {
            InitializeComponent();
        }

        private void LetterCard_Click(object sender, MouseButtonEventArgs e)
        {
            Border card = sender as Border;

            selectedLetter = card.DataContext as AlphabetLetter;

            if (selectedLetter == null)
                return;

            DetailUppercase.Text = selectedLetter.Uppercase;
            DetailLowercase.Text = selectedLetter.Lowercase;
            DetailTranscription.Text = selectedLetter.Transcription;

            DetailExampleWord.Text = selectedLetter.ExampleWord;
            DetailTranslation.Text = selectedLetter.Translation;



            AlphabetItems.Visibility = Visibility.Collapsed;
            LetterDetailView.Visibility = Visibility.Visible;
        }
        private void BackToAlphabet_Click(object sender, RoutedEventArgs e)
        {
            LetterDetailView.Visibility = Visibility.Collapsed;
            AlphabetItems.Visibility = Visibility.Visible;
        }
    }
}
