using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using MedesanDalianaLab7.Data;
using System.IO;

namespace MedesanDalianaLab7
{
    public partial class App : Application
    {
        private static ShoppingListDatabase? database;

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        public static ShoppingListDatabase Database
        {
            get
            {
                if (database == null)
                {
                    database = new ShoppingListDatabase(
                        Path.Combine(FileSystem.AppDataDirectory, "ShopList.db3"));
                }

                return database;
            }
        }
    }
}
