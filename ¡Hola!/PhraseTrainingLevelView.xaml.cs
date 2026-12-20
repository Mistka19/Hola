using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace _Hola_
{
    /// <summary>
    /// Логика взаимодействия для PhraseTrainingLevelView.xaml
    /// </summary>
    public partial class PhraseTrainingLevelView : UserControl
    {
        private List<PhraseItem> allPhrases;
        private List<PhraseItem> currentPhrases;

        private PhraseItem? currentPhrase;

        private Random random = new Random();

        private int correctCount = 0;
        private int wrongCount = 0;

        private bool isAnswerChecked = false;
        private bool isInitializing = true;

        public event EventHandler? BackRequested;

        public PhraseTrainingLevelView(IReadOnlyList<PhraseItem> phrases)
        {
            InitializeComponent();

            allPhrases = phrases.ToList();
            currentPhrases = new List<PhraseItem>();

            CategoryComboBox.Items.Add("Все категории");
            var categories = allPhrases
                .Select(phrase => phrase.Category)
                .Distinct()
                .OrderBy(category => category);

            foreach (var category in categories)
            {
                CategoryComboBox.Items.Add(category);
            }

            CategoryComboBox.SelectedIndex = 0;

            isInitializing = false;

            currentPhrases = allPhrases.ToList();

            ShowNextPhrase();
        }

        private void CheckAnswer_Click(object sender, RoutedEventArgs e)
        {
            if (currentPhrase == null || isAnswerChecked)
                return;

            string userAnswer = AnswerTextBox.Text;

            if (string.IsNullOrWhiteSpace(userAnswer))
            {
                ResultText.Text = "Введи перевод фразы";
                return;
            }

            bool isCorrect = currentPhrase.Check(userAnswer);

            if (isCorrect)
            {
                correctCount++;

                ResultText.Text = "Правильно! ¡Muy bien!";
                ResultText.Foreground = Brushes.DarkGreen;
            }
            else
            {
                wrongCount++;

                ResultText.Text =
                    $"Неверно. Правильный ответ: {currentPhrase.Russian}";
                ResultText.Foreground = Brushes.DarkRed;
            }

            CorrectCountText.Text = correctCount.ToString();
            WrongCountText.Text = wrongCount.ToString();

            isAnswerChecked = true;

            CheckButton.IsEnabled = false;
            NextButton.Visibility = Visibility.Visible;
        }

        private void HintButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentPhrase == null)
                return;

            if (string.IsNullOrWhiteSpace(currentPhrase.Clue))
            {
                HintText.Text = "Для этой фразы подсказки нет";
            }
            else
            {
                HintText.Text = currentPhrase.Clue;
            }

            HintBorder.Visibility = Visibility.Visible;
        }

        private void NextPhrase_Click(object sender, RoutedEventArgs e)
        {
            if (currentPhrase == null || !isAnswerChecked)
                return;

            currentPhrases.Remove(currentPhrase);

            if (currentPhrases.Count == 0)
            {
                ShowTrainingCompleted();
                return;
            }

            ShowNextPhrase();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isInitializing)
                return;

            string? selectedCategory = CategoryComboBox.SelectedItem?.ToString();

            if (selectedCategory == "Все категории")
            {
                currentPhrases = allPhrases.ToList();
            }
            else
            {
                currentPhrases = allPhrases
                    .Where(phrase => phrase.Category == selectedCategory)
                    .ToList();
            }

            ShowNextPhrase();
        }

        private void ShowNextPhrase()
        {
            HintBorder.Visibility = Visibility.Collapsed;

            if (currentPhrases.Count == 0)
            {
                currentPhrase = null;

                SpanishText.Text = "Нет фраз в этой категории";
                AnswerTextBox.Clear();

                CheckButton.IsEnabled = false;
                NextButton.Visibility = Visibility.Collapsed;

                ResultText.Text = "";

                return;
            }

            currentPhrase = currentPhrases[random.Next(currentPhrases.Count)];

            SpanishText.Text = currentPhrase.Spanish;
            AnswerTextBox.Clear();
            ResultText.Text = "";

            isAnswerChecked = false;

            CheckButton.IsEnabled = true;
            NextButton.Visibility = Visibility.Collapsed;
        }

        private void ShowTrainingCompleted()
        {
            currentPhrase = null;

            SpanishText.Text = "¡Nivel completado!";

            AnswerTextBox.Clear();
            AnswerTextBox.IsEnabled = false;

            CheckButton.IsEnabled = false;
            NextButton.Visibility = Visibility.Collapsed;

            ResultText.Text =
                $"Все фразы пройдены!\n\n" +
                $"Правильных ответов: {correctCount}\n" +
                $"Ошибок: {wrongCount}";

            ResultText.Foreground = Brushes.DarkGreen;
        }
    }
}