using TermPlanner.Views;
namespace TermPlanner
{
    public partial class App : Application
    {
        public App()
        {	
        	// Loads the project's settings like the app's icon and such.  
            InitializeComponent();
			
			// Creates a new instance of the Term List page.  
            TermList term_list = new();
            
            // Creates a navigable page out of the Term List page.  
            NavigationPage np_term_list = new(term_list);

			// Sets the application's MainPage to the Term List page.  
            MainPage = np_term_list;
        }
    }
}
