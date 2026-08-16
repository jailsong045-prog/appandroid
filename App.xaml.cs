using appandroid.Helpers;

namespace appandroid
{
    public partial class App : Application
    {
        static SQLiteDatabaseHelper _db;

        public static SQLiteDatabaseHelper Database
        {
            get
            {
                if (_db == null)
                {
                    string libDir = FileSystem.AppDataDirectory;
                    string dbPath = Path.Combine(libDir, "compras.db3");
                    _db = new SQLiteDatabaseHelper(dbPath);
                }
                return _db;
            }
        }

        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.ListaProduto());
        }
    }
}