using System;
using System.Windows;
using System.Windows.Controls;

namespace rota
{
    public partial class Window4 : Window
    {
        public Window4()
        {
            InitializeComponent();

            // Устанавливаем текущую дату
            DatePicker.SelectedDate = DateTime.Today;

            // Устанавливаем значения по умолчанию
            CategoryComboBox.SelectedIndex = 0;
            TimeComboBox.SelectedIndex = 0;
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем выбранную категорию
            string category = "";
            if (CategoryComboBox.SelectedItem is ComboBoxItem categoryItem)
            {
                category = categoryItem.Content?.ToString() ?? "";
            }

            // Получаем выбранное время
            string time = "";
            if (TimeComboBox.SelectedItem is ComboBoxItem timeItem)
            {
                time = timeItem.Content?.ToString() ?? "";
            }

            // Парсим время
            DateTime taskDateTime = DatePicker.SelectedDate ?? DateTime.Today;
            if (!string.IsNullOrEmpty(time) && time.Contains(":"))
            {
                var timeParts = time.Split(':');
                if (timeParts.Length == 2)
                {
                    if (int.TryParse(timeParts[0], out int hours) &&
                        int.TryParse(timeParts[1], out int minutes))
                    {
                        taskDateTime = taskDateTime.Date.AddHours(hours).AddMinutes(minutes);
                    }
                }
            }
            else
            {
                // Если время не указано, используем текущее время
                taskDateTime = taskDateTime.Date.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute);
            }

            // Создаем новую задачу
            var newTask = new Window5.TaskItem
            {
                Title = TitleTextBox.Text,
                Category = category,
                Description = DescriptionTextBox.Text,
                DateTime = taskDateTime,
                IsCompleted = false
            };

            // Создаем и показываем Window5
            Window5 window5 = new Window5(newTask);
            window5.Show();

            // Закрываем текущее окно
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Просто открываем Window5 без создания задачи
            Window5 window5 = new Window5();
            window5.Show();

            // Закрываем текущее окно
            this.Close();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Не используется
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Не используется
        }
    }
}