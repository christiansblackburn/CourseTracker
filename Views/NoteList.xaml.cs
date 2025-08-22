namespace CourseTracker.Views;
using CourseTracker.Models;
using CourseTracker.Services;

public partial class NoteList : ContentPage
{
    private Note? SelectedNote { get; set; }
    
    // This is the course for which all the notes will be associated.
    private readonly Course crs_page;

    public NoteList(Course course)
    {
        InitializeComponent();

        // Records the term to display.
        crs_page = course;
    }


    protected override async void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();
		
		// Sets the page's title to the course's title followed by " Notes".  
        lbl_page_title.Text = $"{crs_page.Title} Notes";

        // Redraws the CollectionView and clears the selected note.
        await RefreshNotes();
    }


    private async Task RefreshNotes()
    {
    	// Empties the collection view.  
        cv_notes.ClearLogicalChildren();
        
		// Repopulates it with the current note list.          
        cv_notes.ItemsSource = await DB.NotesInCourse(crs_page.ID);

        // Clears the note selection, otherwise clicking an action before you've selected a note 
        // may use whichever note was interacted with the last time this page was visible.
        SelectedNote = null;

    }
	
	/// <summary> Sends the user back to the main Term list page without any confirmation.
	/// </summary>
    private async void btn_back_Clicked(object sender, EventArgs e)
    {
        // Goes back to the Terms List page (main page).
        await Navigation.PopAsync();
    }


    private async void btn_add_Clicked(object sender, EventArgs e)
    {
        // Creates a nearly empty note object that knows which course it's associated with.
        Note note = new(CourseID: crs_page.ID);

        // Passes the note object onto the NoteEdit page to fill in the rest of the 
        // information.
        await Navigation.PushAsync(new NoteEdit(note));
    }


    private async void btn_edit_Clicked(object sender, EventArgs e)
    {
        /*
         * Makes sure an operation is possible by making sure there are elements to operate on and 
         * that an element is selected.  If either of those scenarios aren't true an error message
         * is displayed.  If the operation is possible, then the user sees a Yes/No dialog.  If the 
         * user answers [Yes] then...
         */
        if (await App.OperationPossible(
            str_operation: "edit",
            str_item_type: "note",
            int_count: await DB.NotesInCourseCount(crs_page.ID),
            str_selected_title: SelectedNote?.Title.ToString(),
            bol_confirm: false,
            cp_input: this
            ))
        {

            // Passes the note onto the NoteEdit page to edit the note.
            await Navigation.PushAsync(new NoteEdit(SelectedNote));
        }
    }


    private async void btn_delete_Clicked(object sender, EventArgs e)
    {
        /*
         * Makes sure an operation is possible by making sure there are elements to operate on and 
         * that an element is selected.  If either of those scenarios aren't true an error message
         * is displayed.  If the operation is possible, then the user sees a Yes/No dialog.  If the
         * user answers [Yes] then...
         */
        if (await App.OperationPossible(
            str_operation: "delete",
            str_item_type: "note",
            int_count: await DB.NotesInCourseCount(crs_page.ID),
            str_selected_title: SelectedNote?.Title.ToString(),
            bol_confirm: true,
            cp_input: this
            ))
        {

            // Deletes the note from the database.  
            await DB.NoteDelete(SelectedNote.ID);

            // TODO Figure out how to get the CollectionView to just update this single record.
            // Deletes the note from the visible collection so the user sees immediate results.  
            //cv_notes.SelectedItem.(SelectedNote);
            await RefreshNotes();

            // Makes sure to clear the selected record so it doesn't try and delete or edit
            // nothing.  
            SelectedNote = null;
        }
    }


    private void cv_notes_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Stores the selected note in a page-wide variable.
        SelectedNote = (Note)cv_notes.SelectedItem;
    }
}
