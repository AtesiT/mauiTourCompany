using mauiTourCompany.Models;
using mauiTourCompany.Pages;

namespace mauiTourCompany
{
    public partial class App : Application
    {
        public static User CurrentUser { get; set; }

        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new LoginPage());
        }
    }
}