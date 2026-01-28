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
                category = categoryItem.Content?.ToString() ?? "Дом";
            }

            // Получаем выбранное время
            string time = "";
            if (TimeComboBox.SelectedItem is ComboBoxItem timeItem)
            {
                time = timeItem.Content?.ToString() ?? "18:00";
            }

            // Создаем новую задачу (правильно используем класс TaskItem)
            var newTask = new TaskItem
            {
                Title = TitleTextBox.Text,
                Category = category,
                Description = DescriptionTextBox.Text,
                Date = DatePicker.SelectedDate ?? DateTime.Today,
                Time = time,
                IsCompleted = false
            };

            try
            {
                // Инициализируем словарь данных (если еще не инициализирован)
                TaskDataManager.Initialize();

                // Сохраняем задачу в словарь данных
                TaskDataManager.AddTask(newTask);

                // Показываем сообщение об успехе
                MessageBox.Show($"Задача '{newTask.Title}' успешно создана!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Открываем Window5
                Window5 window5 = new Window5();
                window5.Show();

                // Закрываем текущее окно
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении задачи: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Просто открываем Window5 без создания задачи
            try
            {
                Window5 window5 = new Window5();
                window5.Show();

                // Закрываем текущее окно
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Не используется
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Не используется
        }

        // Обработчик для кнопки статистики (если добавите кнопку в XAML)
        private void ShowStatsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TaskDataManager.Initialize();
                var stats = TaskDataManager.GetStatistics();

                string message = "📊 Статистика задач:\n\n";
                foreach (var stat in stats)
                {
                    message += $"• {stat.Key}: {stat.Value}\n";
                }

                MessageBox.Show(message, "Статистика",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении статистики: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}