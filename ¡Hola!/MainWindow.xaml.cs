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
        private void ShowHome()
        {
            var view = new HomeView();
            view.LevelSelected += (s, e) => OpenLevel(e.LevelNumber);
            ContentHost.Content = view;
        }

        private void OpenLevel(int number)
        {
            switch (number)
            {
                case 1:
                    var alphabet = new AlphabetView(...);
                    alphabet.BackRequested += (s, e) => ShowHome();
                    ContentHost.Content = alphabet;
                    break;
                    // case 2: карточки слов — добавишь позже
            }
        }
    }
}