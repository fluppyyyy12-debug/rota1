using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace rota.View
{
    /// <summary>
    /// Логика взаимодействия для TaskListPage1.xaml
    /// </summary>
    public partial class TaskListPage1 : Page
    {
        public TaskListPage1()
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
            TaskListPage3 page3 = new TaskListPage3();

            // Используем навигацию вместо Show()
            NavigationService.Navigate(page3);
        }

        // Добавьте этот метод для обработки кнопки "Регистрация"
        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            // Создаем экземпляр TaskListPage2 вместо Window2
            TaskListPage2 registrationPage = new TaskListPage2();

            // Используем навигацию вместо Show()
            NavigationService.Navigate(registrationPage);

            // Удаляем this.Close() - для Page он не нужен
        }
    }
}
