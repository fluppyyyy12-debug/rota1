using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    /// Логика взаимодействия для TaskListPage4.xaml
    /// </summary>
    public partial class TaskListPage4 : Page
    {
        public TaskListPage4()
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

                // Переходим на TaskListPage5 (бывшее Window5)
                NavigationService.Navigate(new TaskListPage5());

                // this.Close(); // УДАЛИТЬ эту строку - она не нужна для Page
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении задачи: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Просто переходим на TaskListPage5 без создания задачи
            try
            {
                // Переходим на TaskListPage5 (бывшее Window5)
                NavigationService.Navigate(new TaskListPage5());

                // this.Close(); // УДАЛИТЬ эту строку - она не нужна для Page
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при переходе на страницу: {ex.Message}",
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

        // Дополнительный метод, если нужно вернуться назад
        private void GoBackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                // Если некуда возвращаться, переходим на главную страницу
                NavigationService.Navigate(new TaskListPage1());
            }
        }
    }
}