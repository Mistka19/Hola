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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AlphabetStorage alphabetStorage;
        private List<WordItem> allWords;
        private WordStorage wordStorage;
        private PhraseStorage phraseStorage;
        private LevelManager levelManager;
        public MainWindow()
        {
            InitializeComponent();
            InitializeLevels();
            ShowHome();
        }
        private void InitializeLevels()
        {
            string alphabetPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data",
                "alphabet.json");

            alphabetStorage = new AlphabetStorage();
            alphabetStorage.LoadFromJson(alphabetPath);
            AlphabetLevel alphabetLevel = new AlphabetLevel(alphabetStorage.Letters);
            string wordsPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data",
                "words.json");
            wordStorage = new WordStorage();
            wordStorage.LoadFromJson(wordsPath);
            WordLevel wordLevel = new WordLevel(wordStorage.Words);
            string phrasesPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data",
                "phrases.json");
            phraseStorage = new PhraseStorage();
            phraseStorage.LoadFromJson(phrasesPath);
            WordTrainingLevel trainingLevel = new WordTrainingLevel();
            PhraseTrainingLevel phraseTrainingLevel = new PhraseTrainingLevel();
            levelManager = new LevelManager(
                new List<LearningLevel>
                {
                    alphabetLevel,
                    wordLevel,
                    trainingLevel,
                    phraseTrainingLevel
                });
        }
        private void ShowHome()
        {
            var view = new HomeView(levelManager.Levels);

            view.LevelSelected += (sender, e) =>
            {
                OpenLevel(e.LevelNumber);
            };

            ContentHost.Content = view;
        }

        // Открываем выбранный уровень
        private void OpenLevel(int number)
        {
            LearningLevel level = levelManager.GetLevel(number);

            if (level is AlphabetLevel alphabetLevel)
            {
                var view = new AlphabetView(alphabetLevel.Letters);

                view.BackRequested += (sender, e) =>
                {
                    levelManager.CompleteLevel(1);
                    ShowHome();
                };

                view.LetterSelected += (sender, e) =>
                {
                    ShowLetterDetails(e.Letter);
                };

                ContentHost.Content = view;
            }
            else if (level is WordLevel wordLevel)
            {
                var view = new WordLearningView(wordStorage, phraseStorage);

                view.WordSelected += (sender, e) =>
                {
                    ShowWordDetails(e.Word);
                };

                view.PhraseSelected += (sender, e) =>
                {
                    ShowPhraseDetails(e.Phrase);
                };

                view.BackRequested += (sender, e) =>
                {
                    levelManager.CompleteLevel(2);
                    ShowHome();
                };

                ContentHost.Content = view;
            }
            else if (level is WordTrainingLevel wordTrainingLevel)
            {
                var view = new WordTrainingView(wordStorage.Words);

                view.BackRequested += (sender, e) =>
                {
                    levelManager.CompleteLevel(3);
                    ShowHome();
                };

                ContentHost.Content = view;
            }
            else if (level is PhraseTrainingLevel phraseTrainingLevel)
            {
                var view = new PhraseTrainingLevelView(phraseStorage.Phrases);

                view.BackRequested += (sender, e) =>
                {
                    levelManager.CompleteLevel(4);
                    ShowHome();
                };

                ContentHost.Content = view;
            }
        }

        // Показываем подробности выбранной буквы
        private void ShowLetterDetails(AlphabetLetter letter)
        {
            var view = new LetterDetailView(letter);

            view.BackRequested += (sender, e) =>
            {
                OpenLevel(1);
            };

            ContentHost.Content = view;
        }

        private void ShowWordDetails(WordItem word)
        {
            var view = new WordDetailView(word);

            view.BackRequested += (sender, e) =>
            {
                OpenLevel(2);
            };

            ContentHost.Content = view;
        }

        private void ShowPhraseDetails(PhraseItem phrase)
        {
            var view = new PhraseDetailView(phrase);

            view.BackRequested += (sender, e) =>
            {
                OpenLevel(2);
            };

            ContentHost.Content = view;
        }

    }
}