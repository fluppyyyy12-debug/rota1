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
    /// Логика взаимодействия для TaskListPage2.xaml
    /// </summary>
    public partial class TaskListPage2 : Page
    {
        public TaskListPage2()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Обработчик изменения текста
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Обработчик кнопки "Зарегистрироваться"
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            TaskListPage1 mainPage = new TaskListPage1();
            NavigationService.Navigate(mainPage);
        }
    }
}
