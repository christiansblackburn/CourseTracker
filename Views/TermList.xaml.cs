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
        // If there aren't any terms to edit then...
        // (This must occur before checking if Selectedterm is null, because it's also null
        // when no terms exist to edit.)
        if (await DB.TermCount() == 0)
        {

            // Let the user know why they can't proceed in a MessageBox.
            await DisplayAlert(
                 title: "No data",
                 message: "There aren't any more terms to edit.",
                 cancel: "OK"
             );

            // Avoids further processing.
            return;
        }

        // If nothing is selected to edit then...
        if (SelectedTerm == null)
        {
            // Let the user know why they can't proceed in a MessageBox.
            await DisplayAlert(
                 title: "Nothing to Edit",
                 message: "Please select the term you'd like to edit and try again.",
                 cancel: "OK"
             );

            // Avoids further processing.
            return;
        }

        // Edits the selected term in a new page.
        await Navigation.PushAsync(new TermEdit(SelectedTerm));
    }


    private async void btn_delete_Clicked(object sender, EventArgs e)
    {
        // If there aren't any terms to delete then...
        // (This must occur before checking if SelectedTerm is null, because it's also null
        // when no terms exist to delete.)
        if (await DB.TermCount() == 0)
        {

            // Let the user know why they can't proceed in a MessageBox.
           await DisplayAlert(
                title: "No data",
                message: "There aren't any more terms to delete.",
                cancel: "OK"
            );

            // Avoids further processing.
            return;
        }

        // If no term is selected to delete then...
        else if (SelectedTerm == null)
        {
            // Let the user know why they can't proceed in a MessageBox.
           await DisplayAlert(
                title: "No selection",
                message: "Please click on the term you'd like to delete and try again.",
                cancel: "OK"
            );

            // Avoids further processing.
            return;
        }

        // Asks the user to confirm the deletion and if they click [Yes] then...
        if (await DisplayAlert(
            title: "Delete?",
            message: $"Would you like to delete the \"{SelectedTerm.Title}\" term?",
            accept: "Yes",
            cancel: "No"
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
