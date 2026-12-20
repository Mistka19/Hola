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
    /// Логика взаимодействия для WordTrainingView.xaml
    /// </summary>
    public partial class WordTrainingView : UserControl
    {

        private List<WordItem> allWords;
        private List<WordItem> currentWords;

        private WordItem? currentWord;

        private Random random = new Random();

        private int correctCount = 0;
        private int wrongCount = 0;

        private bool isAnswerChecked = false;
        private bool isInitializing = true;
        public event EventHandler? BackRequested;

        public WordTrainingView(IReadOnlyList<WordItem> words)
        {
            InitializeComponent();
            allWords = words.ToList();
            currentWords = new List<WordItem>();
            CategoryComboBox.Items.Add("Все категории");
            var categories = allWords
                            .Select(word => word.Category)
                            .Distinct()
                            .OrderBy(category => category);
            foreach (var category in categories)
            {
                CategoryComboBox.Items.Add(category);
            }
            CategoryComboBox.SelectedIndex = 0;

            isInitializing = false;

            currentWords = allWords.ToList();

            ShowNextWord();

        }

        private void CheckAnswer_Click(object sender, RoutedEventArgs e)
        {
            if (currentWord == null || isAnswerChecked)
                return;
            string userAnswer = AnswerTextBox.Text;
            if (string.IsNullOrWhiteSpace(userAnswer))
            {
                ResultText.Text = "введи перевод слова";
                return;
            }
            bool isCorrect = currentWord.Check(userAnswer);
            if (isCorrect)
            {
                correctCount++;

                ResultText.Text = "правильно! ¡muy bien!";
                ResultText.Foreground = Brushes.DarkGreen;
            }
            else
            {
                wrongCount++;

                ResultText.Text =
                    $"неверно. правильный ответ: {currentWord.Russian}";

                ResultText.Foreground = Brushes.DarkRed;
            }
            CorrectCountText.Text = correctCount.ToString();
            WrongCountText.Text = wrongCount.ToString();
            isAnswerChecked = true;

            CheckButton.IsEnabled = false;
            NextButton.Visibility = Visibility.Visible;
        }

        private void NextWord_Click(object sender, RoutedEventArgs e)
        {
            if (currentWord == null || !isAnswerChecked)
                return;

            currentWords.Remove(currentWord);

            if (currentWords.Count == 0)
            {
                ShowTrainingCompleted();
                return;
            }
            ShowNextWord();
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
                currentWords = allWords.ToList();
            }
            else
            {
                currentWords = allWords
                    .Where(word => word.Category == selectedCategory)
                    .ToList();
            }
            ShowNextWord();
        }

        private void ShowNextWord()
        {
            if (currentWords.Count == 0)
            {
                currentWord = null;

                SpanishText.Text = "Нет слов в этой категории";
                AnswerTextBox.Clear();

                CheckButton.IsEnabled = false;
                NextButton.Visibility = Visibility.Collapsed;

                ResultText.Text = "";

                return;
            }
            currentWord = currentWords[random.Next(currentWords.Count)];
            SpanishText.Text = currentWord.Spanish;
            AnswerTextBox.Clear();
            ResultText.Text = "";

            isAnswerChecked = false;

            CheckButton.IsEnabled = true;
            NextButton.Visibility = Visibility.Collapsed;
        }

        private void ShowTrainingCompleted()
        {
            currentWord = null;

            SpanishText.Text = "¡Nivel completado!";

            AnswerTextBox.Clear();
            AnswerTextBox.IsEnabled = false;

            CheckButton.IsEnabled = false;
            NextButton.Visibility = Visibility.Collapsed;

            ResultText.Text =
                $"Все слова пройдены!\n\n" +
                $"Правильных ответов: {correctCount}\n" +
                $"Ошибок: {wrongCount}";

            ResultText.Foreground = Brushes.DarkGreen;
        }
    }
}
