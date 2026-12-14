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
        public MainWindow()
        {
            InitializeComponent();
            InitializeLevels();
        }

        private AlphabetStorage alphabetStorage;
        private LevelManager levelManager;
        private AlphabetLetter selectedLetter;
        private void InitializeLevels()
        {
            string jsonPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data",
                "alphabet.json");

            alphabetStorage = new AlphabetStorage();
            alphabetStorage.LoadFromJson(jsonPath);

            AlphabetLevel alphabetLevel = new AlphabetLevel(alphabetStorage.Letters);

            levelManager = new LevelManager(new List<LearningLevel>{alphabetLevel});
        }

        private void AlphabetButton_Click(object sender, RoutedEventArgs e)
        {
            LearningLevel level = levelManager.GetLevel(1);

            if (!level.IsUnlocked)
            {
                MessageBox.Show("Этот уровень пока закрыт.");
                return;
            }

            AlphabetLevel alphabetLevel = (AlphabetLevel)level;

            AlphabetItems.ItemsSource = alphabetLevel.Letters;

            HomeView.Visibility = Visibility.Collapsed;
            AlphabetView.Visibility = Visibility.Visible;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AlphabetView.Visibility = Visibility.Collapsed;
            HomeView.Visibility = Visibility.Visible;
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