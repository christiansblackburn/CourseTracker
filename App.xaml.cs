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
                str_return += $"{str_word[..1].ToUpper()}" +
                              $"{str_word[1..].ToLower()} ";
            }

            // Trims off the last character of the string which is an extraneous space.  
            str_return = str_return[..^1];

            // Returns the likely modified string to the caller.
            return str_return;
        }


        /// <summary>
        /// Makes sure an operation is possible by making sure there are elements to operate on and 
        /// that an element is selected.  If either of those scenarios aren't true an error message 
        /// is displayed.  If the operation is possible, the user sees a confirmation dialog and if 
        /// they answer [Yes] the function returns true.
        /// </summary>
        /// <param name="str_operation">The operation to perform on the item selected item.</param>
        /// <param name="str_item_type">The type of item being operated on.</param>
        /// <param name="int_count">The number of items that exist in their table.</param>
        /// <param name="str_selected_title">The title of the selected course or term.</param>
        /// <param name="cp_input">The content page to display the messages over.</param>

        /// <returns>Returns true if the operation is possible and the user wants to proceed.
        /// </returns>
        public static async Task<bool> OperationPossible(string str_operation, string str_item_type, 
                                                         int int_count, string? str_selected_title,
                                                         ContentPage cp_input
                                                         )
        {
            // If there aren't any items to interact with then...
            // (This must occur before checking if the selected item's title is empty, because it's 
            // also empty when no items exist to delete.)
            if (int_count == 0)
            {

                // Let the user know why they can't proceed in a MessageBox.
                await cp_input.DisplayAlert(
                     title: "No data",
                     message: $"There aren't any more {str_item_type}s to {str_operation}.",
                     cancel: "OK"
                 );

                // Let's the caller know not to proceed.
                return false;
            }

            // If no item is selected to perform an action on then...
            else if (string.IsNullOrEmpty(str_selected_title))
            {
                // Let the user know why they can't proceed in a MessageBox.
                await cp_input.DisplayAlert(
                     title: "No selection",
                     message: $"Please click on the {str_item_type} you'd like to " +
                              $"{str_operation} and try again.",
                     cancel: "OK"
                 );

                // Let's the caller know not to proceed.
                return false;
            }

            // Asks the user to confirm the operation.  Returns true if the user wants to proceed.
            return await cp_input.DisplayAlert(
                title: $"{TitleCase(str_operation)}?",
                message: $"Would you like to {str_operation} the \"{str_selected_title}\" " +
                         $"{str_item_type}?",
                accept: "Yes",
                cancel: "No"
                );
        }
    }
}
