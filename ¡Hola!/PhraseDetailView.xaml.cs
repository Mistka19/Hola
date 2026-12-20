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
    /// Логика взаимодействия для WordDetailView.xaml
    /// </summary>
    public partial class PhraseDetailView : UserControl
    {
        public event EventHandler? BackRequested;
        public PhraseDetailView(PhraseItem phrase)
        {
            InitializeComponent();
            SpanishText.Text = phrase.Spanish;
            TranscriptionText.Text = phrase.Clue;
            RussianText.Text = phrase.Russian;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
