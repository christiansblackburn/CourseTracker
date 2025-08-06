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


        /// <summary>
        /// Returns a modified string where each word is in title case.
        /// </summary>
        /// <param name="str_input">The input string to modify.</param>
        public static string TitleCase(string str_input)
        {
            // The string returned to the caller.
            string str_return = "";

            // Splits the input string into an array of separate words.  
            string[] str_words = str_input.Split(' ');

            // Loops through each word in the string.
            foreach (string str_word in str_words)
            {
                // Capitalizes the first letter of the word and makes sure the remainder of the
                // word is in lowercase. Then it appends the modified word to the return string 
                // along with a trailing space, so there's a space between words in the output. 
                str_return += $"{str_word.Substring(0, 1).ToUpper()}" +
                              $"{str_word.Substring(1).ToLower()} ";
            }

            // Trims off the last character of the string which is an extraneous space.  
            str_return = str_return.Substring(0, str_return.Length - 1);

            // Returns the likely modified string to the caller.
            return str_return;
        }
    }
}
