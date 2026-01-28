using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;

namespace rota
{
    public partial class Window5 : Window
    {
        private List<TaskItem> activeTasks = new List<TaskItem>();
        private List<TaskItem> completedTasks = new List<TaskItem>();
        private TaskItem selectedTask = null;
        private bool isHistoryMode = false;

        public class TaskItem
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
            public DateTime DateTime { get; set; }
            public bool IsCompleted { get; set; }
            public DateTime? CompletedTime { get; set; }
            public Border TaskElement { get; set; }
            public CheckBox CheckBoxElement { get; set; }
        }

        // Конструктор по умолчанию
        public Window5() : this(null)
        {
        }

        // Конструктор с передачей новой задачи
        public Window5(TaskItem newTask)
        {
            InitializeComponent();
            InitializeSampleData();

            // Если передана новая задача, добавляем ее
            if (newTask != null)
            {
                activeTasks.Add(newTask);
            }

            ShowActiveTasks();
        }

        private void InitializeSampleData()
        {
            // Если уже есть задачи (передана новая), не добавляем примеры
            if (activeTasks.Count == 0)
            {
                // Активные задачи (примеры)
                activeTasks.Add(new TaskItem
                {
                    Title = "Помыть посуду",
                    Description = "Помыть всю грязную посуду на кухне",
                    Category = "Дом",
                    DateTime = DateTime.Today.AddHours(18),
                    IsCompleted = false
                });

                activeTasks.Add(new TaskItem
                {
                    Title = "Подготовить отчет",
                    Description = "Подготовить ежемесячный отчет для начальства",
                    Category = "Работа",
                    DateTime = DateTime.Today.AddHours(14),
                    IsCompleted = false
                });
            }

            // Выполненные задачи (примеры)
            completedTasks.Add(new TaskItem
            {
                Title = "Сделать домашнее задание",
                Description = "Выполнить задания по математике и физике",
                Category = "Учеба",
                DateTime = DateTime.Today.AddDays(-1).AddHours(16),
                IsCompleted = true,
                CompletedTime = DateTime.Today.AddDays(-1).AddHours(18)
            });

            completedTasks.Add(new TaskItem
            {
                Title = "Сходить в магазин",
                Description = "Купить продукты на неделю",
                Category = "Дом",
                DateTime = DateTime.Today.AddDays(-2).AddHours(12),
                IsCompleted = true,
                CompletedTime = DateTime.Today.AddDays(-2).AddHours(13)
            });
        }

        private void ShowActiveTasks()
        {
            isHistoryMode = false;
            TasksButton.Style = (Style)FindResource("ActiveTabButtonStyle");
            HistoryButton.Style = (Style)FindResource("TabButtonStyle");
            RefreshTasksList(activeTasks);
        }

        private void ShowCompletedTasks()
        {
            isHistoryMode = true;
            HistoryButton.Style = (Style)FindResource("ActiveTabButtonStyle");
            TasksButton.Style = (Style)FindResource("TabButtonStyle");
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

            // Сохраняем ссылку на чекбокс
            task.CheckBoxElement = checkBox;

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
            timeText.Text = task.DateTime.ToString("HH:mm");

            // Добавляем элементы
            stackPanel.Children.Add(checkBox);
            stackPanel.Children.Add(timeText);
            taskBorder.Child = stackPanel;

            // Клик по всей задаче
            taskBorder.MouseLeftButtonUp += (s, e) =>
            {
                SelectTask(task);
            };

            // Сохраняем ссылку
            task.TaskElement = taskBorder;

            // Добавляем в интерфейс
            TasksStackPanel.Children.Add(taskBorder);
        }

        private void SelectTask(TaskItem task)
        {
            // Снимаем выделение с предыдущей задачи
            if (selectedTask != null && selectedTask.TaskElement != null)
            {
                selectedTask.TaskElement.Background = Brushes.White;
            }

            // Выделяем новую задачу
            selectedTask = task;
            if (task.TaskElement != null)
            {
                task.TaskElement.Background = new SolidColorBrush(Color.FromArgb(50, 173, 216, 230));
            }

            ShowTaskDetails(task);
        }

        private void ShowTaskDetails(TaskItem task)
        {
            DetailTitle.Content = task.Title;
            DetailDescription.Text = task.Description;

            if (isHistoryMode && task.CompletedTime.HasValue)
            {
                // Для истории показываем время выполнения
                DetailTime.Content = $"Выполнено в: {task.CompletedTime.Value.ToString("HH:mm")}";
                DetailDate.Content = task.CompletedTime.Value.ToString("dd MMMM yyyy");
                CompleteButton.Visibility = Visibility.Collapsed;
                DeleteButton.Content = "Удалить из истории";
            }
            else
            {
                // Для активных задач показываем время выполнения
                DetailTime.Content = $"Время: {task.DateTime.ToString("HH:mm")}";
                DetailDate.Content = task.DateTime.ToString("dd MMMM yyyy");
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
            task.IsCompleted = true;
            task.CompletedTime = DateTime.Now;

            // Перемещаем из активных в выполненные
            activeTasks.Remove(task);
            completedTasks.Add(task);

            // Обновляем списки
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

                ClearTaskDetails();
                selectedTask = null;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Открываем Window4 для создания новой задачи
            Window4 window4 = new Window4();
            window4.Show();

            // Закрываем текущее окно
            this.Close();
        }
    }
}