
using System;
using System.Windows;
using System.Windows.Controls;

namespace _Hola_
{
    public partial class WordLearningView : UserControl
    {
        private WordsView wordsView;
        private PhrasesView phrasesView;

        public event EventHandler? BackRequested;

        public event EventHandler<WordsView.WordSelectedEventArgs>? WordSelected;
        public event EventHandler<PhrasesView.PhraseSelectedEventArgs>? PhraseSelected;

        public WordLearningView(WordStorage wordStorage, PhraseStorage phraseStorage)
        {
            InitializeComponent();

            wordsView = new WordsView(wordStorage);
            phrasesView = new PhrasesView(phraseStorage);

            wordsView.WordSelected += (sender, e) =>
            {
                WordSelected?.Invoke(this, e);
            };

            phrasesView.PhraseSelected += (sender, e) =>
            {
                PhraseSelected?.Invoke(this, e);
            };

            BackButton.Click += BackButton_Click;
            WordsTabButton.Click += WordsTabButton_Click;
            PhrasesTabButton.Click += PhrasesTabButton_Click;

            ShowWords();
        }

        // Показываем экран со словами
        private void ShowWords()
        {
            LearningContent.Content = wordsView;
        }

        // Показываем экран с фразами
        private void ShowPhrases()
        {
            LearningContent.Content = phrasesView;
        }

        private void WordsTabButton_Click(object sender, RoutedEventArgs e)
        {
            ShowWords();
        }

        private void PhrasesTabButton_Click(object sender, RoutedEventArgs e)
        {
            ShowPhrases();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
