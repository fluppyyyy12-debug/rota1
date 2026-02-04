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

namespace rota
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Загружаем стартовую страницу сразу при запуске
            MainFrame.Navigate(new View.TaskListPage1());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Теперь кнопка будет просто переходить на TaskListPage1
            MainFrame.Navigate(new View.TaskListPage1());

            // УДАЛИТЬ: window1.Show(); и this.Close();
        }
    }
}