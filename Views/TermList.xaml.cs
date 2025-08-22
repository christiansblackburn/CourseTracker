namespace CourseTracker.Views;
using CourseTracker.Models;
using CourseTracker.Services;


public partial class TermList : ContentPage
{
    private Term? SelectedTerm { get; set; }

    public TermList()
    {
        // Draws the ContentPage's controls.  
        InitializeComponent();
    }


    protected override async void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();

        // Redraws the CollectionView and clears the selected term.
        await RefreshTerms();

    }


    private async Task RefreshTerms()
    {
        // Empties the collection view.
        cv_terms.ClearLogicalChildren();

        // Reloads the collection view with data.  
        cv_terms.ItemsSource = await DB.TermList();

        // Clears the term selection; otherwise, clicking an action without having selected a term 
        // will use whichever course was interacted with the last time this page was visible.
        SelectedTerm = null;
    }


    private async void btn_courses_Clicked(object sender, EventArgs e)
    {
        /*
         * Makes sure an operation is possible by making sure there are elements to operate on and 
         * that an element is selected.  If either of those scenarios aren't true an error message
         * is displayed.  If the operation is possible, then the user sees a Yes/No dialog.  If the 
         * user answers [Yes] then...
         */
        if (await App.OperationPossible(
            str_operation: "view the courses of",
            str_item_type: "term",
            int_count: await DB.TermCount(),
            str_selected_title: SelectedTerm?.Title.ToString(),
            bol_confirm: false,
            cp_input: this
            ))
        {
// The SelectedTerm's isn't read in unless it's already populated per the if clause above.  So 
// there's no need for Visual Studio to warn that SelectedTerm might be null here.
#nullable disable
            // Navigates to the Course List page for the selected term.
            await Navigation.PushAsync(new CourseList(SelectedTerm));
#nullable enable
        }
    }


    private async void btn_add_Clicked(object sender, EventArgs e)
    {
    	// Moves the user over to the TermEdit ContentPage to make a new term.  
        await Navigation.PushAsync(new TermEdit(null));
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
            str_item_type: "term",
            int_count: await DB.TermCount(),
            str_selected_title: SelectedTerm?.Title.ToString(),
            bol_confirm: false,
            cp_input: this
            ))
        {

            // Edits the selected term in a new page.
            await Navigation.PushAsync(new TermEdit(SelectedTerm));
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
            str_item_type: "term",
            int_count: await DB.TermCount(), 
            str_selected_title: SelectedTerm?.Title.ToString(),
            bol_confirm: true,
            cp_input: this
            ))
        {

// The SelectedTerm isn't read in unless it's already populated per the if clause above.  
// So there's no need for Visual Studio to warn that SelectedTerm might be null here.
#nullable disable
            // Deletes the term from the database.  
            await DB.TermDelete(SelectedTerm.ID);
#nullable enable

            // TODO Figure out how to get the CollectionView to just update this single record.
            // Deletes the term from the visible collection so the user sees immediate results.  
            //cv_terms.SelectedItem.(SelectedTerm);
            await RefreshTerms();

            // Makes sure to clear the selected record so it doesn't try and delete or edit
            // nothing.  
            SelectedTerm = null;
        }
    }


    private void cv_terms_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Stores the selected Term in a page-wide variable.
        SelectedTerm = (Term)cv_terms.SelectedItem;
    }

    /*  This didn't work, because single taps stopped selecting a record.
    private async void CollectionViewRow_DoubleTapped(object sender, TappedEventArgs e)
    {
        // Edits the selected term in a new page.
        await Navigation.PushAsync(new TermEdit(SelectedTerm));   
          
    }
    */
}
