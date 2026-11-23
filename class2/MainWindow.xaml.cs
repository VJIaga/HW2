using System.Windows;

namespace Lesson4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Check_Answers(object sender, RoutedEventArgs e)
        {
            int totalCoins = 0;

            if (Q1_Correct.IsChecked == true)
            {
                totalCoins += 10;
            }

            if (Q2_Correct1.IsChecked == true) totalCoins += 5;
            if (Q2_Correct2.IsChecked == true) totalCoins += 5;
            if (Q2_Wrong1.IsChecked == true) totalCoins -= 5;
            if (Q2_Wrong2.IsChecked == true) totalCoins -= 5;

            if (Q3_Correct.IsChecked == true)
            {
                totalCoins += 10;
            }

            if (Q4_Correct1.IsChecked == true) totalCoins += 5;
            if (Q4_Correct2.IsChecked == true) totalCoins += 5;
            if (Q4_Correct3.IsChecked == true) totalCoins += 5;
            if (Q4_Wrong1.IsChecked == true) totalCoins -= 5;

            if (Q5_Correct.IsChecked == true)
            {
                totalCoins += 10;
            }

            if (totalCoins < 0)
            {
                totalCoins = 0;
            }

            Result.Text = $"Количество очков: {totalCoins}";

            MessageBox.Show($"Ваш результат: {totalCoins} очков!", "Викторина завершена");
        }
    }
}