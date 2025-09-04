using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace QuizApp
{
    public partial class MainWindow : Window
    {
        private List<QuizQuestion> questions;
        private int currentIndex = 0;
        private int score = 0;

        private DispatcherTimer timer;
        private int timeLeft = 15;
        private bool answered = false;

        public MainWindow()
        {
            InitializeComponent();
            questions = QuestionLoader.LoadQuestions("Data/questions.json");

            // Setup timer
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            ShowQuestion();
        }

        private void ShowQuestion()
        {
            if (currentIndex >= questions.Count)
            {
                EndQuiz();
                return;
            }

            var q = questions[currentIndex];
            QuestionText.Text = q.Question;
            Option1.Content = q.Options[0];
            Option2.Content = q.Options[1];
            Option3.Content = q.Options[2];
            Option4.Content = q.Options[3];
            ScoreText.Text = $"Score: {score}";

            // Reset timer
            timeLeft = 15;
            TimerText.Text = $"Time Left: {timeLeft}s";
            timer.Start();

            // Reset button colors
            ResetButtonColors();

            answered = false;

            // Update progress bar
            ProgressBarQuiz.Maximum = questions.Count;
            ProgressBarQuiz.Value = currentIndex;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                TimerText.Text = $"Time Left: {timeLeft}s";
            }
            else
            {
                timer.Stop();
                NextQuestion();
            }
        }

        private async void Option_Click(object sender, RoutedEventArgs e)
        {
            if (answered) return; // prevent double clicking
            answered = true;

            timer.Stop();

            var button = (System.Windows.Controls.Button)sender;
            int selectedIndex = int.Parse(button.Name.Last().ToString()) - 1;

            if (selectedIndex == questions[currentIndex].AnswerIndex)
            {
                score++;
                button.Background = System.Windows.Media.Brushes.Green;
            }
            else
            {
                button.Background = System.Windows.Media.Brushes.Red;
                HighlightCorrectAnswer();
            }

            await Task.Delay(1500); // wait before next question
            NextQuestion();
        }

        private void NextQuestion()
        {
            currentIndex++;
            ShowQuestion();
        }

        private void ResetButtonColors()
        {
            var defaultColor = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(52, 152, 219));

            Option1.Background = defaultColor;
            Option2.Background = defaultColor;
            Option3.Background = defaultColor;
            Option4.Background = defaultColor;
        }

        private void HighlightCorrectAnswer()
        {
            int correctIndex = questions[currentIndex].AnswerIndex;
            switch (correctIndex)
            {
                case 0: Option1.Background = System.Windows.Media.Brushes.Green; break;
                case 1: Option2.Background = System.Windows.Media.Brushes.Green; break;
                case 2: Option3.Background = System.Windows.Media.Brushes.Green; break;
                case 3: Option4.Background = System.Windows.Media.Brushes.Green; break;
            }
        }

        private void EndQuiz()
        {
            MessageBox.Show($"Quiz Over! Your score: {score}/{questions.Count}");
        }
    }
}
