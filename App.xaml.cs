using CourseTracker.Views;
namespace CourseTracker
{
    public partial class App : Application
    {
        // Makes sure the notification ID is unique for each notification.  
        public static int int_notification_id = 0;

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
        /// <param name="bol_confirm">
        /// True confirms the operation when a selected records is available.
        /// </param>
        /// <param name="cp_input">The content page to display the messages over.</param>
        /// <returns>Returns true if the operation is possible and the user wants to proceed.
        /// </returns>
        public static async Task<bool> OperationPossible(string str_operation, string str_item_type, 
                                                         int int_count, string? str_selected_title,
                                                         bool bol_confirm, ContentPage cp_input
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
                     message: $"There currently aren't any {str_item_type}s to {str_operation}.",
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

            // If the operation itself should be confirmed then...
            if (bol_confirm)
            { 
	            // Asks the user to confirm the operation.  Returns true if the user wants to proceed.
	            return await cp_input.DisplayAlert(
	                title: $"{TitleCase(str_operation)}?",
	                message: $"Would you like to {str_operation} the \"{str_selected_title}\" " +
	                         $"{str_item_type}?",
	                accept: "Yes",
	                cancel: "No"
	           		);

            }

            // If the operation itself doesn't need confirmation then...
            else
            {
                // Let's the caller know it's safe to proceed.
                return true;
            }
        }


        /// <summary>This displays an error message if the input field hasn't been populated by the 
        /// user.  It also sets focus on the relevant control.
        /// </summary>
        /// <param name="obj_control">The control to set focus on when empty.</param>
        /// <param name="str_value">The text value the user entered or selected.</param>
        /// <param name="str_field_name">A user-friendly name for the field.</param>
        /// <param name="str_item_type">The type of item being operated on.</param>
        /// <param name="cp_input">The content page to display the messages over.</param>
        /// <returns>Returns true if a field hasn't been populated with a value.</returns>
        public static async Task<bool> FieldEmpty(object obj_control, string? str_value,
                                            string str_field_name, string str_item_type, 
                                            ContentPage cp_input)
        {

            // If the user failed to enter a value then...
            if (String.IsNullOrEmpty(str_value))
            {
                // Let's the user know they need to correct their input.  
                await cp_input.DisplayAlert(
                    title: $"{App.TitleCase(str_field_name)} Unspecified",
                    message: $"The {str_item_type}'s {str_field_name} is empty.  Would you " +
                    		 $"please specify a {str_field_name} and try again?",
                    cancel: "OK"
                );

                // If the input control is an Entry (TextBox) then...
                if (obj_control is Entry ent_input)
                {
                    // Places focus on the field so the user can easily enter a value.
                    ent_input.Focus();

                }

                // If the input control is an Editor (Multi-line textbox) then...
                else if (obj_control is Editor edt_input)
                {

                    // Places focus on the field so the user can easily enter a value.
                    edt_input.Focus();
                }

                // If the input control is a Picker (DropDownListBox) then...
                else if (obj_control is Picker pkr_input)
                {

                    // Places focus on the field so the user can easily enter a value.
                    pkr_input.Focus();
                }

                // If the input control is unsupported then...
                else
                {
                    // Describes the issue so the developer can fix it.  
                    throw new Exception("FieldEmpty() received an unsupported input control " +
                    	"type:\n" +
                        $"obj_control: {obj_control}\n" +
                        $"str_value: {str_value}\n" +
                        $"{str_field_name}");
                }

                // Let's the caller know the field is empty.
                return true;
            }

            // Let's the caller know the field was populated.
            return false;
        }


        /// <summary>Asks the user if they want to discard their changes in a Yes/No dialog.
        /// </summary>
        /// <param name="str_item_type">The type of item being operated on.</param>
        /// <param name="cp_input">The content page to display the messages over.</param>
        /// <returns>Returns true if the user clicks [Yes] to discard.</returns>
        public static async Task<bool> DiscardChanges(string str_item_type, ContentPage cp_input)
        {
            // Asks the user if they want to discard their changes storing the answer as a boolean
            // (true = Yes).  
            bool discard = await cp_input.DisplayAlert(
                title: $"Discard {str_item_type} changes?",
                message: "Are you sure you want to discard any changes you made to the " +
                            $"{str_item_type}?",
                accept: "Yes",
                cancel: "No"
            );

            // Let's the caller know whether or not the user wants to discard their changes.
            return discard;
        }


        /// <summary>
        /// This displays an error message and sets focus on the starting DatePicker control if the 
        /// incoming start date is after the end date.
        /// </summary>
        /// <param name="dpr_start">The starting date picker control.</param>
        /// <param name="dpr_end">The ending date picker control.</param>
        /// <param name="str_desc">A user friendly name for the timeframe being evaluated.</param>
        /// <param name="cp_input">The content page to display the messages over.</param>
        /// <returns>Returns true if the start date is after the end date.</returns>
        public static async Task<bool> StartAfterEnd(DatePicker dpr_start, DatePicker dpr_end,
                                               string str_desc, ContentPage cp_input)
        {
            // If the Term starts after it ends then...
            if (dpr_start.Date > dpr_end.Date)
            {
                // Let's the user know they need to correct their input.
                await cp_input.DisplayAlert(
                    title: $"{App.TitleCase(str_desc)} Timeframe Invalid",
                    message: $"The {str_desc}'s start date is after its end date.  " +
                            "Would you please confirm the start and end dates and try again?",
                    cancel: "OK"
                );

                // Places focus on the starting DateTimePicker so the user can easily correct the date 
                // range.
                dpr_start.Focus();

                // Let's the caller know the timeframe is invalid.
                return true;
            }

            // Let's the caller know the timeframe is valid.
            return false;
        }


        /// <summary>
        /// Checks the child's timeframe to make sure the start date is after the end date.  Then 
        /// it makes sure the child's timeframe doesn’t extend beyond the edges of the parent’s 
        /// timeframe.  If either of these error conditions occur, the user sees an error message, 
        /// one of the child's DatePicker controls receives focus, and this function returns true.        
        /// </summary>
        /// <param name="str_parent">>A user friendly name for the parent timeframe.</param>
        /// <param name="dt_parent_start">Stores the start date of the parent event.</param>
        /// <param name="dt_parent_end">Stores the end date of the parent event.</param>
        /// <param name="str_child">A user friendly name for the timeframe being evaluated.</param>
        /// <param name="dpr_start">The starting date picker control for the child event.</param>
        /// <param name="dpr_end">The ending date picker control for the child event.</param>
        /// <param name="cp_input">The content page to display the messages over.</param>

        public static async Task<bool> ChildTimeframeInvalid(string str_parent, 
                                                            DateTime dt_parent_start,
                                                            DateTime dt_parent_end, 
                                                            string str_child,
                                                            DatePicker dpr_start,
                                                            DatePicker dpr_end,
                                                            ContentPage cp_input)
        {

            // If the child's start date is after the child's end date then...
            if (await App.StartAfterEnd(dpr_start, dpr_end, str_child, cp_input))
            {
                // Let's the caller know the child's timeframe is invalid.
                return true;
            }

            // If the child's start date is before the parent's start date then...
            if (dpr_start.Date < dt_parent_start)
            {
                // Let's the user know they need to correct their input.
                await cp_input.DisplayAlert(
                    title: $"{App.TitleCase(str_child)} Timeframe Invalid",
                    message: $"The {str_child}'s timeframe is invalid.  Its start date " +
                             $"({dpr_start.Date:d}) is before the {str_parent}'s start date " +
                             $"({dt_parent_start:d}).  Would you please adjust the start date " +
                             "and try again?",
                    cancel: "OK"
                );

                // Places focus on the starting DateTimePicker so the user can easily correct the 
                // date range.
                dpr_start.Focus();

                // Let's the caller know the child's timeframe is invalid.
                return true;
            }

            // If the child's end date is after the parent's end date then...
            if (dpr_end.Date > dt_parent_end)
            {
                // Let's the user know they need to correct their input.
                await cp_input.DisplayAlert(
                    title: $"{App.TitleCase(str_child)} Timeframe Invalid",
                    message: $"The {str_child}'s timeframe is invalid.  Its end date " +
                             $"({dpr_end.Date:d}) is after the {str_parent}'s end date " +
                             $"({dt_parent_end:d}).  Would you please adjust the end date and " +
                             "try again?",
                    cancel: "OK"
                );

                // Places focus on the ending DateTimePicker so the user can easily correct the 
                // date range.
                dpr_end.Focus();

                // Let's the caller know the child's timeframe is invalid.
                return true;
            }

            // Let's the caller know the child's timeframe is valid.
            return false;
        }
    }
}
