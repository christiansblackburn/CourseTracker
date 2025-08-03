using TermPlanner.Views;
namespace TermPlanner
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
			
			// Creates a new instance of the main page.  
            MainPage main_page = new();
            
            // Creates a navigable page out of the main page.  
            NavigationPage np_main = new(main_page);

			// Sets the application's MainPage to Term View page.  
            MainPage = np_main;
        }
    }
}
