using ShopList.Maui.Data;

namespace ShopList.Maui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            InicializeDb();
        }

        private async void InicializeDb()
        {
            await AppSqliteDataBase.InicializeDataBaseAsync();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}