namespace TermPlanner.Views;
using TermPlanner.Models;
using TermPlanner.Services;

public partial class CourseList : ContentPage
{
    private Course? SelectedCourse { get; set; }

    public CourseList()
    {
        InitializeComponent();
    }


    protected override async void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();
        
        // TODO replace this with the name of the actual course:
        lbl_page_title.Text = "Course name";

        await RefreshCourses();
    }


    private async Task RefreshCourses()
    {
        cv_courses.ClearLogicalChildren();
        cv_courses.ItemsSource = await DB.CourseFullList();
        
    }


    private async void btn_add_Clicked(object sender, EventArgs e)
    {
        //await Navigation.PushAsync(new CourseEdit(null));
    }


    private async void btn_edit_Clicked(object sender, EventArgs e)
    {
       // await Navigation.PushAsync(new CourseEdit(SelectedCourse));
    }


    private async void btn_delete_Clicked(object sender, EventArgs e)
    {
        // If there aren't any courses to delete then...
        // (This must occur before checking if SelectedCourse is null, because it's also null
        // when no courses exist to delete.)
        if (await DB.CourseCount() == 0)
        {

            // Let the user know why they can't proceed in a MessageBox.
           await DisplayAlert(
                title: "No data",
                message: "There aren't any more courses to delete.",
                cancel: "OK"
            );

            // Avoids further processing.
            return;
        }

        // If no course is selected to delete then...
        else if (SelectedCourse == null)
        {
            // Let the user know why they can't proceed in a MessageBox.
           await DisplayAlert(
                title: "No selection",
                message: "Please click on the course you'd like to delete and try again.",
                cancel: "OK"
            );

            // Avoids further processing.
            return;
        }

        // Asks the user to confirm the deletion and if they click [Yes] then...
        if (await DisplayAlert(
            title: "Delete?",
            message: $"Would you like to delete the \"{SelectedCourse.Title}\" course?",
            accept: "Yes",
            cancel: "No"
            ))
        {

            // Deletes the course from the database.  
            await DB.CourseDelete(SelectedCourse.ID);

            // TODO Figure out how to get the CollectionView to just update this single record.
            // Deletes the course from the visible collection so the user sees immediate results.  
            //cv_courses.SelectedItem.(SelectedCourse);
            await RefreshCourses();

            // Makes sure to clear the selected record so it doesn't try and delete or edit
            // nothing.  
            SelectedCourse = null;
        }
    }


    private async void cv_courses_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectedCourse = (Course)cv_courses.SelectedItem;
    }
}
