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
using System.Windows.Shapes;

namespace rota
{
    /// <summary>
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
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
            // Если все проверки пройдены, переходим на Window3
            Window1 mainWindow = new Window1();
            mainWindow.Show();
            this.Close();
        }
    }
}