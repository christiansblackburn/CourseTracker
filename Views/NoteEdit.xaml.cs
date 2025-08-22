namespace CourseTracker.Views;
using CourseTracker.Models;
using CourseTracker.Services;


public partial class NoteEdit : ContentPage
{
    // If I made the crs_page property read-only then it wouldn't be able to save your changes.
#pragma warning disable IDE0044

    // Stores the course the page is interacting with.
    private Note not_page;

    // Stores the note's state before the user has a chance to make any changes using the on screen
    // controls.  
    private Note not_start;

#pragma warning restore IDE0044

    public NoteEdit(Note note)
	{
        // Draws the ContentPage's controls. 
        InitializeComponent();

        // Records the input note in a document-wide variable so other blocks can view it.  
        not_page = note;

        // Stores the note's state before the user has a chance to make any changes using the on 
        // screen controls.  
        not_start = new Note(not_page.ID, not_page.CourseID, not_page.Title, not_page.Message, 
                             not_page.DateModified);

    }


	/// <summary>This sets the default values for controls or loads in the current values if the 
	/// user is editing a pre-existing not_page.
	/// </summary>
    protected override void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();

        // If the user is editing a record then...
        if (not_page.ID != 0)
        {
            // Sets the page's title.
            lbl_page_title.Text = "Edit Note";

        	// Updates the onscreen controls with the values for the note being edited.
            ent_title.Text = not_page.Title.ToString();
            edt_message.Text = not_page.Message.ToString();

            // TODO Display the note's current modification date in a label.
        }

        // If the user is creating a new record then...
        else
        {
            // Sets the page's title.
            lbl_page_title.Text = "Add Note";
        }
        
        // Places focus on the top and left-most control.
        ent_title.Focus();
    }


    protected override bool OnBackButtonPressed()
    {

        // Prevents the user from leaving the page via keyboard shortcut or right-clicking.  This 
        // is necessary to force them to either click [Save] or [Cancel]. 
        return true;

    }


    private async void btn_save_clicked(object sender, EventArgs e)
    {
        // Stores any error message returned by the save process.
        string str_error = "";

        // If either of the required fields are empty then...
        if (await App.FieldEmpty(ent_title, ent_title.Text, "title", "note", this) 
            || await App.FieldEmpty(edt_message, edt_message.Text, "message", "note", this))
        {
            // Avoids saving the invalid not_page.
            return;
        }
		
		// Updates the page's note object with any onscreen changes.
        save_state();

        // Saves the note data and stores any error messages that might be returned.    
        str_error = await DB.NoteSaveIssue(not_page);

        // If something went wrong with the save process then...
        if (str_error != "")
        {
            // Let's the user know what went wrong with saving their note record.
            await DisplayAlert(
                title: "Issue saving",
                message: str_error,
                cancel: "OK"
            );
        }

        // If the save operation completed successfully then...
        else
        {
			// Goes back to the Notes List page (main page).
			await Navigation.PopAsync();
        }
    }


    private async void btn_cancel_clicked(object sender, EventArgs e)
    {
        // Determines whether or not the user is allowed to leave this page.
        bool bol_leave = false;

        // Saves any onscreen changes the user has made to the note.
        save_state();

        // If there aren't any unsaved changes to the current note then...
        if (not_page.Equals(not_start))
        {
            // Alows the user to leave the current page without any prompting.
            bol_leave = true;
        }

        // If there are unsaved changes to the current note then...
        else
        { 
            // Displays a dialog asking the user if they want to discard their changes saving true 
            // if they click [Yes] or false if they click [No].
            bol_leave = await App.DiscardChanges("note", this);
        }

        // If the user is allowed to leave the current page then...
        if (bol_leave) 
        { 
            // Goes back to the Notes List page (main page), discarding any changes.
            await Navigation.PopAsync();
        }
    }


    private async void btn_share_clicked(object sender, EventArgs e)
    {
        // Creates a Share request with the note's title and message.
        var shareRequest = new ShareTextRequest
        {
            Title = $"Share Note", 
            Text =  $"Title: {not_page.Title}\n" +
                    $"Message: {not_page.Message}\n" +
                    $"Last Modified: {not_page.DateModified}",
        };

        // Shares the note text.
        await Microsoft.Maui.ApplicationModel.DataTransfer.Share.RequestAsync(shareRequest);

    }

    /// <summary>
    /// Updates the page's note object with any onscreen changes.
    /// </summary>
    private void save_state()
    {
        // Updates the note object with the current values in the on screen controls.  
        not_page.Title = ent_title.Text;
        not_page.Message = edt_message.Text;
    }
}