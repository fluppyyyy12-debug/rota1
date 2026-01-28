using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace rota
{
    public static class TaskDataManager
    {
        // Путь к файлу с данными
        private static readonly string DataFilePath = "tasks_data.json";

        // Словарь данных: ключ - ID пользователя, значение - список его задач
        private static Dictionary<string, List<TaskItem>> _userTasks = new Dictionary<string, List<TaskItem>>();

        // Текущий пользователь (пока фиксированный)
        private static string _currentUserId = "user_alex";

        // Инициализация словаря данных
        public static void Initialize()
        {
            LoadData();

            // Если для текущего пользователя нет списка задач, создаем пустой список
            if (!_userTasks.ContainsKey(_currentUserId))
            {
                _userTasks[_currentUserId] = new List<TaskItem>();
                SaveData();
            }
        }

        // Загрузка данных из файла
        private static void LoadData()
        {
            if (File.Exists(DataFilePath))
            {
                try
                {
                    string json = File.ReadAllText(DataFilePath);
                    _userTasks = JsonConvert.DeserializeObject<Dictionary<string, List<TaskItem>>>(json)
                                 ?? new Dictionary<string, List<TaskItem>>();
                }
                catch (Exception ex)
                {
                    // В случае ошибки создаем новый словарь
                    _userTasks = new Dictionary<string, List<TaskItem>>();
                    Console.WriteLine($"Ошибка загрузки данных: {ex.Message}");
                }
            }
        }

        // Сохранение данных в файл
        public static void SaveData()
        {
            try
            {
                string json = JsonConvert.SerializeObject(_userTasks, Formatting.Indented);
                File.WriteAllText(DataFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения данных: {ex.Message}");
            }
        }

        // ============= CRUD операции для задач =============

        // 1. Добавить новую задачу
        public static void AddTask(TaskItem task)
        {
            if (!_userTasks.ContainsKey(_currentUserId))
                _userTasks[_currentUserId] = new List<TaskItem>();

            _userTasks[_currentUserId].Add(task);
            SaveData();
        }

        // 2. Получить ВСЕ задачи текущего пользователя
        public static List<TaskItem> GetAllTasks()
        {
            if (_userTasks.ContainsKey(_currentUserId))
                return _userTasks[_currentUserId];
            return new List<TaskItem>();
        }

        // 3. Получить АКТИВНЫЕ задачи (не выполненные)
        public static List<TaskItem> GetActiveTasks()
        {
            var allTasks = GetAllTasks();
            return allTasks.Where(t => !t.IsCompleted).ToList();
        }

        // 4. Получить ВЫПОЛНЕННЫЕ задачи
        public static List<TaskItem> GetCompletedTasks()
        {
            var allTasks = GetAllTasks();
            return allTasks.Where(t => t.IsCompleted).ToList();
        }

        // 5. Получить задачи по КАТЕГОРИИ
        public static List<TaskItem> GetTasksByCategory(string category)
        {
            var allTasks = GetAllTasks();
            return allTasks.Where(t => t.Category == category).ToList();
        }

        // 6. Найти задачу по НАЗВАНИЮ - ИСПРАВЛЕНО!
        public static List<TaskItem> FindTasksByTitle(string searchText)
        {
            var allTasks = GetAllTasks();

            // Проверяем на null или пустую строку
            if (string.IsNullOrWhiteSpace(searchText))
                return allTasks;

            // Преобразуем в нижний регистр для поиска без учета регистра
            string searchLower = searchText.ToLower();

            return allTasks.Where(t =>
                t.Title.ToLower().Contains(searchLower)
            ).ToList();
        }

        // 7. Удалить задачу
        public static bool DeleteTask(TaskItem taskToDelete)
        {
            if (_userTasks.ContainsKey(_currentUserId))
            {
                bool removed = _userTasks[_currentUserId].Remove(taskToDelete);
                if (removed)
                {
                    SaveData();
                    return true;
                }
            }
            return false;
        }

        // 8. Обновить задачу (пометить как выполненную)
        public static void MarkTaskAsCompleted(TaskItem task)
        {
            task.IsCompleted = true;
            task.CompletedDate = DateTime.Now;
            SaveData();
        }

        // 9. Очистить все выполненные задачи
        public static void ClearCompletedTasks()
        {
            if (_userTasks.ContainsKey(_currentUserId))
            {
                _userTasks[_currentUserId] = GetActiveTasks();
                SaveData();
            }
        }

        // 10. Получить статистику
        public static Dictionary<string, int> GetStatistics()
        {
            var allTasks = GetAllTasks();

            var stats = new Dictionary<string, int>
            {
                { "Всего задач", allTasks.Count },
                { "Активные", allTasks.Count(t => !t.IsCompleted) },
                { "Выполненные", allTasks.Count(t => t.IsCompleted) },
                { "На сегодня", allTasks.Count(t => t.Date.Date == DateTime.Today) }
            };

            // Статистика по категориям
            var categories = new List<string> { "Дом", "Работа", "Учеба", "Отдых" };
            foreach (var category in categories)
            {
                int count = allTasks.Count(t => t.Category == category);
                if (count > 0)
                {
                    stats[category] = count;
                }
            }

            return stats;
        }

        // 11. Экспорт задач в файл
        public static void ExportTasks(string filePath)
        {
            var tasks = GetAllTasks();
            string json = JsonConvert.SerializeObject(tasks, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        // 12. Импорт задач из файла
        public static void ImportTasks(string filePath)
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    var importedTasks = JsonConvert.DeserializeObject<List<TaskItem>>(json);

                    if (importedTasks != null)
                    {
                        if (!_userTasks.ContainsKey(_currentUserId))
                            _userTasks[_currentUserId] = new List<TaskItem>();

                        _userTasks[_currentUserId].AddRange(importedTasks);
                        SaveData();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка импорта: {ex.Message}");
                }
            }
        }

        // 13. Создать тестовые данные (для отладки)
        public static void CreateSampleData()
        {
            var sampleTasks = new List<TaskItem>
            {
                new TaskItem
                {
                    Title = "Помыть посуду",
                    Category = "Дом",
                    Description = "Помыть всю грязную посуду на кухне",
                    Date = DateTime.Today,
                    Time = "18:00"
                },
                new TaskItem
                {
                    Title = "Подготовить отчет",
                    Category = "Работа",
                    Description = "Подготовить ежемесячный отчет для начальства",
                    Date = DateTime.Today,
                    Time = "14:00"
                },
                new TaskItem
                {
                    Title = "Сделать домашнее задание",
                    Category = "Учеба",
                    Description = "Выполнить задания по математике",
                    Date = DateTime.Today.AddDays(-1),
                    Time = "16:00",
                    IsCompleted = true,
                    CompletedDate = DateTime.Today.AddDays(-1).AddHours(18)
                }
            };

            _userTasks[_currentUserId] = sampleTasks;
            SaveData();
        }
    }
}