namespace TermPlanner.Views;
using TermPlanner.Models;
using TermPlanner.Services;

public partial class TermList : ContentPage
{
    private Term? SelectedTerm { get; set; }

    public TermList()
    {
        InitializeComponent();
    }


    protected override async void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();

        await RefreshTerms();

    }


    private async Task RefreshTerms()
    {
        cv_terms.ClearLogicalChildren();
        cv_terms.ItemsSource = await DB.TermFullList();
        
    }


    private async void btn_courses_Clicked(object sender, EventArgs e)
    {
        // if no term is currently selected then...
        if (SelectedTerm == null)
        {

            // Let the user know why they can't proceed in a MessageBox.
            await DisplayAlert(
                 title: "No term selected",
                 message: "Please select a term before trying to view its courses.",
                 cancel: "OK"
             );

            // Avoids further processing.
            return;
        }

        // Navigates to the Course List page for the selected term.
        await Navigation.PushAsync(new CourseList(SelectedTerm));
    }


    private async void btn_add_Clicked(object sender, EventArgs e)
    {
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
            cp_input: this
            ))
        { 

            // Deletes the term from the database.  
            await DB.TermDelete(SelectedTerm.ID);

            // TODO Figure out how to get the CollectionView to just update this single record.
            // Deletes the term from the visible collection so the user sees immediate results.  
            //cv_terms.SelectedItem.(SelectedTerm);
            await RefreshTerms();

            // Makes sure to clear the selected record so it doesn't try and delete or edit
            // nothing.  
            SelectedTerm = null;
        }
    }


    private async void cv_terms_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectedTerm = (Term)cv_terms.SelectedItem;
    }
}
