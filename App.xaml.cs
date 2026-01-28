using System.Windows;

namespace rota
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Убедитесь, что здесь НЕТ открытия Window5
            // Должно быть только автоматическое открытие MainWindow через StartupUri
        }
    }
}