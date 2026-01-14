using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace rota
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Обработчик изменения текста
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Обработчик кнопки "Войти"

            // Получаем значения из текстовых полей
            string email = "";
            string password = "";

            // Ищем текстовые поля в Grid
            foreach (var child in ((Grid)this.Content).Children)
            {
                if (child is TextBox textBox)
                {
                    if (string.IsNullOrEmpty(email))
                        email = textBox.Text;
                    else if (string.IsNullOrEmpty(password))
                        password = textBox.Text;
                }
            }

            // Валидация email по паттерну *@*.*
            string pattern = @".+@.+\..+";
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, pattern))
            {
                MessageBox.Show("Пожалуйста, введите корректный email адрес\nПример: user@example.com", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Валидация пароля (не менее 6 символов)
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Если все проверки пройдены, переходим на Window3
            Window3 mainWindow = new Window3();
            mainWindow.Show();
            this.Close();
        }

        // Добавьте этот метод для обработки кнопки "Регистрация"
        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            Window2 registrationWindow = new Window2();
            registrationWindow.Show();
            this.Close();
        }
    }
}