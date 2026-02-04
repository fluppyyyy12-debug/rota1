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
    /// Логика взаимодействия для TaskListPage5.xaml
    /// </summary>
    public partial class TaskListPage5 : Page
    {
        private List<TaskItem> activeTasks = new List<TaskItem>();
        private List<TaskItem> completedTasks = new List<TaskItem>();
        private TaskItem selectedTask = null;
        private bool isHistoryMode = false;

        // Конструктор по умолчанию
        public TaskListPage5() : this(null)
        {
        }

        // Конструктор с передачей новой задачи
        public TaskListPage5(TaskItem newTask)
        {
            InitializeComponent();

            // 1. Инициализируем словарь данных
            TaskDataManager.Initialize();

            // 2. Загружаем задачи из словаря
            LoadTasksFromDataManager();

            // 3. Если передана новая задача, добавляем ее
            if (newTask != null)
            {
                AddNewTaskToDataManager(newTask);
            }

            // 4. Показываем активные задачи
            ShowActiveTasks();
        }

        // Метод для загрузки задач из словаря данных
        private void LoadTasksFromDataManager()
        {
            // Очищаем текущие списки
            activeTasks.Clear();
            completedTasks.Clear();

            // Получаем все задачи из словаря данных
            var allTasks = TaskDataManager.GetAllTasks();

            // Разделяем на активные и выполненные
            foreach (var task in allTasks)
            {
                if (task.IsCompleted)
                    completedTasks.Add(task);
                else
                    activeTasks.Add(task);
            }

            // Если задач нет, можно создать тестовые данные
            if (allTasks.Count == 0)
            {
                TaskDataManager.CreateSampleData();
                LoadTasksFromDataManager(); // Перезагружаем
            }
        }

        // Метод для добавления новой задачи в словарь данных
        private void AddNewTaskToDataManager(TaskItem newTask)
        {
            // Добавляем задачу в словарь данных
            TaskDataManager.AddTask(newTask);

            // Обновляем локальные списки
            if (newTask.IsCompleted)
                completedTasks.Add(newTask);
            else
                activeTasks.Add(newTask);
        }

        private void ShowActiveTasks()
        {
            isHistoryMode = false;
            TasksButton.Style = (Style)FindResource("ActiveTabButtonStyle");
            HistoryButton.Style = (Style)FindResource("TabButtonStyle");

            // Получаем активные задачи из словаря данных
            activeTasks = TaskDataManager.GetActiveTasks();
            RefreshTasksList(activeTasks);
        }

        private void ShowCompletedTasks()
        {
            isHistoryMode = true;
            HistoryButton.Style = (Style)FindResource("ActiveTabButtonStyle");
            TasksButton.Style = (Style)FindResource("TabButtonStyle");

            // Получаем выполненные задачи из словаря данных
            completedTasks = TaskDataManager.GetCompletedTasks();
            RefreshTasksList(completedTasks);
        }

        private void RefreshTasksList(List<TaskItem> tasks)
        {
            TasksStackPanel.Children.Clear();

            foreach (var task in tasks)
            {
                AddTaskToUI(task);
            }

            // Сбрасываем выбранную задачу
            if (selectedTask != null && !tasks.Contains(selectedTask))
            {
                selectedTask = null;
                ClearTaskDetails();
            }
        }

        private void AddTaskToUI(TaskItem task)
        {
            // Основной контейнер
            var taskBorder = new Border();
            taskBorder.Style = (Style)FindResource("TaskItemStyle");
            taskBorder.Cursor = Cursors.Hand;

            // События для выделения
            taskBorder.MouseEnter += (s, e) =>
            {
                if (selectedTask != task)
                    taskBorder.Background = new SolidColorBrush(Color.FromArgb(30, 0, 0, 0));
            };

            taskBorder.MouseLeave += (s, e) =>
            {
                if (selectedTask != task)
                    taskBorder.Background = Brushes.White;
            };

            // StackPanel для содержимого
            var stackPanel = new StackPanel();
            stackPanel.Orientation = Orientation.Vertical;

            // Чекбокс
            var checkBox = new CheckBox();
            checkBox.Style = (Style)FindResource("TaskCheckBoxStyle");
            checkBox.IsChecked = task.IsCompleted;
            checkBox.IsEnabled = !isHistoryMode;

            // Текст задачи
            if (task.IsCompleted)
            {
                var textBlock = new TextBlock();
                textBlock.Text = task.Title;
                textBlock.Style = (Style)FindResource("CompletedTaskTextStyle");
                checkBox.Content = textBlock;
            }
            else
            {
                checkBox.Content = task.Title;
            }

            // Обработчик чекбокса
            checkBox.Click += (s, e) =>
            {
                if (!isHistoryMode)
                {
                    MarkTaskAsCompleted(task);
                }
            };

            // Время
            var timeText = new TextBlock();
            timeText.Style = (Style)FindResource("TimeTextStyle");

            // Форматируем время для отображения
            string timeDisplay = task.Time;
            if (!string.IsNullOrEmpty(task.Time))
            {
                // Если время в формате "18:00" или подобном
                if (task.Time.Contains(":"))
                {
                    var parts = task.Time.Split(':');
                    if (parts.Length >= 2)
                    {
                        if (int.TryParse(parts[0], out int hours))
                        {
                            // Форматируем в более читаемый вид
                            if (hours > 12)
                            {
                                timeDisplay = $"{hours - 12}:{parts[1]} PM";
                            }
                            else if (hours == 12)
                            {
                                timeDisplay = $"12:{parts[1]} PM";
                            }
                            else if (hours == 0)
                            {
                                timeDisplay = $"12:{parts[1]} AM";
                            }
                            else
                            {
                                timeDisplay = $"{hours}:{parts[1]} AM";
                            }
                        }
                    }
                }
            }
            timeText.Text = timeDisplay;

            // Добавляем элементы
            stackPanel.Children.Add(checkBox);
            stackPanel.Children.Add(timeText);
            taskBorder.Child = stackPanel;

            // Клик по всей задаче
            taskBorder.MouseLeftButtonUp += (s, e) =>
            {
                SelectTask(task);
            };

            // Добавляем в интерфейс
            TasksStackPanel.Children.Add(taskBorder);
        }

        private void SelectTask(TaskItem task)
        {
            // Снимаем выделение с предыдущей задачи
            if (selectedTask != null)
            {
                // Сбрасываем фон всех задач
                foreach (Border border in TasksStackPanel.Children)
                {
                    border.Background = Brushes.White;
                }
            }

            // Выделяем новую задачу
            selectedTask = task;

            // Находим и выделяем Border выбранной задачи
            foreach (Border border in TasksStackPanel.Children)
            {
                var stackPanel = border.Child as StackPanel;
                if (stackPanel != null && stackPanel.Children.Count > 0)
                {
                    var checkBox = stackPanel.Children[0] as CheckBox;
                    if (checkBox != null)
                    {
                        string taskTitle = "";
                        if (checkBox.Content is TextBlock textBlock)
                            taskTitle = textBlock.Text;
                        else
                            taskTitle = checkBox.Content.ToString();

                        if (taskTitle == task.Title)
                        {
                            border.Background = new SolidColorBrush(Color.FromArgb(50, 173, 216, 230));
                            break;
                        }
                    }
                }
            }

            ShowTaskDetails(task);
        }

        private void ShowTaskDetails(TaskItem task)
        {
            DetailTitle.Content = task.Title;
            DetailDescription.Text = task.Description;

            // Форматируем время для отображения
            string timeDisplay = task.Time;
            if (!string.IsNullOrEmpty(task.Time))
            {
                if (task.Time.Contains(":"))
                {
                    var parts = task.Time.Split(':');
                    if (parts.Length >= 2 && int.TryParse(parts[0], out int hours))
                    {
                        if (hours > 12)
                        {
                            timeDisplay = $"{hours - 12}:{parts[1]} PM";
                        }
                        else if (hours == 12)
                        {
                            timeDisplay = $"12:{parts[1]} PM";
                        }
                        else if (hours == 0)
                        {
                            timeDisplay = $"12:{parts[1]} AM";
                        }
                        else
                        {
                            timeDisplay = $"{hours}:{parts[1]} AM";
                        }
                    }
                }
            }

            if (isHistoryMode && task.CompletedDate.HasValue)
            {
                // Для истории показываем время выполнения
                DetailTime.Content = $"Выполнено в: {task.CompletedDate.Value:HH:mm}";
                DetailDate.Content = task.CompletedDate.Value.ToString("dd MMMM yyyy");
                CompleteButton.Visibility = Visibility.Collapsed;
                DeleteButton.Content = "Удалить из истории";
            }
            else
            {
                // Для активных задач показываем время выполнения
                DetailTime.Content = $"Время: {timeDisplay}";
                DetailDate.Content = task.Date.ToString("dd MMMM yyyy");
                CompleteButton.Visibility = Visibility.Visible;
                DeleteButton.Content = "Удалить";
            }
        }

        private void ClearTaskDetails()
        {
            DetailTitle.Content = "Заголовок";
            DetailTime.Content = "Время";
            DetailDate.Content = "Дата";
            DetailDescription.Text = "Описание задачи будет отображено здесь";
            CompleteButton.Visibility = Visibility.Visible;
            DeleteButton.Content = "Удалить";
        }

        private void MarkTaskAsCompleted(TaskItem task)
        {
            // Помечаем задачу как выполненную в словаре данных
            TaskDataManager.MarkTaskAsCompleted(task);

            // Обновляем локальные списки
            activeTasks.Remove(task);
            task.IsCompleted = true;
            task.CompletedDate = DateTime.Now;
            completedTasks.Add(task);

            // Обновляем отображение
            if (isHistoryMode)
            {
                ShowCompletedTasks();
            }
            else
            {
                ShowActiveTasks();
            }

            ClearTaskDetails();
            selectedTask = null;
        }

        // Обработчики событий кнопок
        private void TasksButton_Click(object sender, RoutedEventArgs e)
        {
            ShowActiveTasks();
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            ShowCompletedTasks();
        }

        private void CompleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTask != null && !isHistoryMode)
            {
                MarkTaskAsCompleted(selectedTask);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTask != null)
            {
                // Удаляем задачу из словаря данных
                bool deleted = TaskDataManager.DeleteTask(selectedTask);

                if (deleted)
                {
                    // Обновляем локальные списки
                    if (isHistoryMode)
                    {
                        completedTasks.Remove(selectedTask);
                        ShowCompletedTasks();
                    }
                    else
                    {
                        activeTasks.Remove(selectedTask);
                        ShowActiveTasks();
                    }
                }

                ClearTaskDetails();
                selectedTask = null;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            TaskListPage4 page4 = new TaskListPage4();
            NavigationService.Navigate(page4);
        }

        // Метод для кнопки статистики (можете добавить кнопку в XAML)
        private void ShowStatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var stats = TaskDataManager.GetStatistics();
                string message = "📊 Статистика задач:\n\n";

                foreach (var stat in stats)
                {
                    message += $"• {stat.Key}: {stat.Value}\n";
                }

                MessageBox.Show(message, "Статистика задач",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при получении статистики: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик для очистки истории (можете добавить кнопку)
        private void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (completedTasks.Count > 0)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить все выполненные задачи ({completedTasks.Count} шт.)?",
                    "Очистка истории", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    TaskDataManager.ClearCompletedTasks();
                    ShowCompletedTasks();
                    MessageBox.Show("История очищена", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Нет выполненных задач для очистки", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
