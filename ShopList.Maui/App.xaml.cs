using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;
using ShopList.Maui.Data;

namespace ShopList.Maui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            InitializeDB();
        }

        private async void InitializeDB()
        {
            await AppSQLiteDatabase.InitializeDatabaseAsync();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}