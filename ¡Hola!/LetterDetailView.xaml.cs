using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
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
        public event EventHandler? BackRequested;
        public LetterDetailView(AlphabetLetter letter)
        {
            InitializeComponent();
            DetailUppercase.Text = letter.Uppercase;
            DetailLowercase.Text = letter.Lowercase;
            DetailTranscription.Text = letter.Transcription;
            DetailExampleWord.Text = letter.ExampleWord;
            DetailTranslation.Text = letter.Translation;

            // Загружаем картинку
            string imagePath = letter.ImagePath.Replace('\\', '/');

            DetailImage.Source = new BitmapImage(
                new Uri($"pack://application:,,,/{imagePath}",
                        UriKind.Absolute));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
