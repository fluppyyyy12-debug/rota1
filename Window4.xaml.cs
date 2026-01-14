using System;
using System.Windows;
using System.Windows.Controls;

namespace rota
{
    public partial class Window4 : Window
    {
        // Событие для передачи созданной задачи
        public static event Action<TaskItem> TaskCreated;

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

            // Создаем новую задачу
            var newTask = new TaskItem
            {
                Title = TitleTextBox.Text,
                Category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Description = DescriptionTextBox.Text,
                Date = DatePicker.SelectedDate ?? DateTime.Today,
                Time = (TimeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                IsCompleted = false
            };

            // Вызываем событие с новой задачей
            TaskCreated?.Invoke(newTask);

            // Закрываем окно
            this.Close();

            MessageBox.Show("Задача создана успешно!", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Остальные методы можно оставить пустыми или удалить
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