namespace TermPlanner.Views;
using TermPlanner.Models;
using TermPlanner.Services;


public partial class NoteEdit : ContentPage
{
    // If I made the crs_page property read-only then it wouldn't be able to save your changes.
#pragma warning disable IDE0044

    // Stores the course the page is interacting with.
    private Note note;

#pragma warning restore IDE0044

    public NoteEdit(Note note)
	{
        // Draws the ContentPage's controls. 
        InitializeComponent();

        // Records the input note in a document-wide variable so other blocks can view it.  
        this.note = note;
	}

	/// <summary>This sets the default values for controls or loads in the current values if the 
	/// user is editing a pre-existing note.
	/// </summary>
    protected async override void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();

        // If the user is editing a record then...
        if (note.ID != 0)
        {
            // Sets the page's title.
            lbl_page_title.Text = "Edit Note";

        	// Updates the onscreen controls with the values for the note being edited.
            ent_title.Text = note.Title.ToString();
            edt_message.Text = note.Message.ToString();

            // TODO display the note's current modification date in a label.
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


    private async void btn_save_clicked(object sender, EventArgs e)
    {
        // Stores any error message returned by the save process.
        string str_error = "";

        // If either of the required fields are empty then...
        if (await App.FieldEmpty(ent_title, ent_title.Text, "title", "note", this) 
            || await App.FieldEmpty(edt_message, edt_message.Text, "message", "note", this))
        {
            // Avoids saving the invalid note.
            return;
        }

        // Creates a new note object using the data the user entered.  
        note.Title = ent_title.Text;
        note.Message = edt_message.Text;

        // Saves the note data and stores any error messages that might be returned.    
        str_error = await DB.NoteSaveIssue(note);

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
        // Asks the user if they want to discard their changes in a Yes/ No dialog.  If they do
        // then...
        if (await App.DiscardChanges("note", this))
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
            Text =  $"Title: {note.Title}\n" +
                    $"Message: {note.Message}\n" +
                    $"Last Modified: {note.DateModified}",
        };

        // Shares the note text.
        await Microsoft.Maui.ApplicationModel.DataTransfer.Share.RequestAsync(shareRequest);

    }
}