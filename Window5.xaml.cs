using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace rota
{
    public partial class Window5 : Window
    {
        // Коллекция для хранения задач
        public ObservableCollection<TaskItem> Tasks { get; set; }

        // Текущая выбранная задача
        private TaskItem _selectedTask;

        public Window5()
        {
            InitializeComponent();

            // Инициализируем коллекцию задач
            Tasks = new ObservableCollection<TaskItem>();

            // Подписываемся на событие создания задачи
            Window4.TaskCreated += Window4_TaskCreated;

            // Добавляем несколько тестовых задач
            AddTestTasks();
        }

        // Обработчик события создания новой задачи
        private void Window4_TaskCreated(TaskItem newTask)
        {
            // Добавляем задачу в коллекцию
            Tasks.Add(newTask);

            // Обновляем UI в основном потоке
            Dispatcher.Invoke(() =>
            {
                // Создаем новый элемент задачи
                AddTaskToUI(newTask);
            });
        }

        // Метод для добавления задачи в UI
        private void AddTaskToUI(TaskItem task)
        {
            // Создаем Border для задачи
            Border taskBorder = new Border
            {
                Style = (Style)FindResource("TaskItemStyle")
            };

            // Создаем StackPanel внутри Border
            StackPanel innerStackPanel = new StackPanel();

            // Создаем CheckBox
            CheckBox checkBox = new CheckBox
            {
                Content = task.Title,
                Style = (Style)FindResource("TaskCheckBoxStyle"),
                IsChecked = task.IsCompleted,
                Tag = task // Сохраняем задачу в Tag
            };

            // Создаем TextBlock для времени
            TextBlock timeTextBlock = new TextBlock
            {
                Text = task.Time,
                Style = (Style)FindResource("TimeTextStyle")
            };

            // Добавляем элементы в StackPanel
            innerStackPanel.Children.Add(checkBox);
            innerStackPanel.Children.Add(timeTextBlock);

            // Добавляем StackPanel в Border
            taskBorder.Child = innerStackPanel;

            // Добавляем обработчики событий
            checkBox.Click += (s, e) => TaskCheckBox_Click(s, e, task);
            taskBorder.MouseDown += (s, e) => TaskBorder_MouseDown(s, e, task);

            // Добавляем Border в StackPanel задач
            TasksStackPanel.Children.Add(taskBorder);
        }

        // Обработчик клика по CheckBox задачи
        private void TaskCheckBox_Click(object sender, RoutedEventArgs e, TaskItem task)
        {
            // Обновляем статус задачи
            task.IsCompleted = ((CheckBox)sender).IsChecked == true;

            // Обновляем детали если эта задача выбрана
            if (_selectedTask == task)
            {
                ShowTaskDetails(task);
            }

            e.Handled = true; // Предотвращаем всплытие события
        }

        // Обработчик клика по Border задачи
        private void TaskBorder_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e, TaskItem task)
        {
            // Выбираем задачу и показываем ее детали
            _selectedTask = task;
            ShowTaskDetails(task);
        }

        // Метод для отображения деталей задачи в правой панели
        private void ShowTaskDetails(TaskItem task)
        {
            if (task == null) return;

            // Обновляем элементы правой панели
            DetailTitle.Content = task.Title;
            DetailTime.Content = task.Time;
            DetailDate.Content = task.Date.ToString("dd MMMM yyyy");
            DetailDescription.Text = task.Description;

            // Обновляем статус кнопки "Готово"
            CompleteButton.Content = task.IsCompleted ? "Выполнено" : "Готово";
            CompleteButton.Background = task.IsCompleted ?
                new SolidColorBrush(Color.FromArgb(0xFF, 0x48, 0xBB, 0x78)) : // Зеленый для выполненных
                new SolidColorBrush(Color.FromArgb(0xFF, 0xEC, 0x78, 0x78));  // Красный для невыполненных
        }

        // Метод для добавления тестовых задач
        private void AddTestTasks()
        {
            var testTasks = new[]
            {
                new TaskItem {
                    Title = "Go fishing with Stephen",
                    Time = "9:00am",
                    Date = DateTime.Today,
                    Description = "Пойти на рыбалку с Стивеном",
                    IsCompleted = false
                },
                new TaskItem {
                    Title = "Read the book Zlatan",
                    Time = "9:00am",
                    Date = DateTime.Today.AddDays(1),
                    Description = "Прочитать книгу Златана",
                    IsCompleted = false
                },
                new TaskItem {
                    Title = "Meet according with design team...",
                    Time = "9:00am",
                    Date = DateTime.Today.AddDays(2),
                    Description = "Встреча с командой дизайнеров",
                    IsCompleted = false
                }
            };

            // Добавляем тестовые задачи в UI
            foreach (var task in testTasks)
            {
                Tasks.Add(task);
                AddTaskToUI(task);
            }

            // Показываем первую задачу в деталях
            if (testTasks.Length > 0)
            {
                _selectedTask = testTasks[0];
                ShowTaskDetails(testTasks[0]);
            }
        }

        // Обработчик кнопки "+" (открыть Window4)
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно создания задачи
            Window4 window4 = new Window4();
            window4.Show();
        }

        // Обработчик кнопки "Готово"
        private void CompleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask == null)
            {
                MessageBox.Show("Выберите задачу!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Меняем статус задачи
            _selectedTask.IsCompleted = !_selectedTask.IsCompleted;

            // Обновляем детали задачи
            ShowTaskDetails(_selectedTask);

            // Обновляем CheckBox в списке задач
            UpdateTaskCheckBox(_selectedTask);

            MessageBox.Show($"Задача отмечена как {(_selectedTask.IsCompleted ? "выполненная" : "невыполненная")}",
                "Статус задачи", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Метод для обновления CheckBox в списке задач
        private void UpdateTaskCheckBox(TaskItem task)
        {
            foreach (var child in TasksStackPanel.Children)
            {
                if (child is Border border && border.Child is StackPanel stackPanel)
                {
                    if (stackPanel.Children[0] is CheckBox checkBox && checkBox.Tag == task)
                    {
                        checkBox.IsChecked = task.IsCompleted;
                        break;
                    }
                }
            }
        }

        // Обработчик кнопки "Удалить"
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Подтверждение удаления
            var result = MessageBox.Show($"Вы уверены, что хотите удалить задачу '{_selectedTask.Title}'?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Удаляем задачу из коллекции
                Tasks.Remove(_selectedTask);

                // Удаляем задачу из UI
                RemoveTaskFromUI(_selectedTask);

                // Очищаем выбранную задачу
                _selectedTask = null;

                // Очищаем детали
                ClearTaskDetails();

                MessageBox.Show("Задача удалена!", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Метод для удаления задачи из UI
        private void RemoveTaskFromUI(TaskItem task)
        {
            for (int i = 0; i < TasksStackPanel.Children.Count; i++)
            {
                if (TasksStackPanel.Children[i] is Border border && border.Child is StackPanel stackPanel)
                {
                    if (stackPanel.Children[0] is CheckBox checkBox && checkBox.Tag == task)
                    {
                        TasksStackPanel.Children.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        // Метод для очистки деталей задачи
        private void ClearTaskDetails()
        {
            DetailTitle.Content = "Заголовок";
            DetailTime.Content = "18:00";
            DetailDate.Content = "01 Января 2022";
            DetailDescription.Text = "Lorem ipsum dolor sit amet, consectetur adipiscing.";
            CompleteButton.Content = "Готово";
            CompleteButton.Background = new SolidColorBrush(Color.FromArgb(0xFF, 0xEC, 0x78, 0x78));
        }

        // Очистка при закрытии окна
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Window4.TaskCreated -= Window4_TaskCreated;
        }
    }
}