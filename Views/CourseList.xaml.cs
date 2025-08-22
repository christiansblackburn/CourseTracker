namespace CourseTracker.Views;
using CourseTracker.Models;
using CourseTracker.Services;

public partial class CourseList : ContentPage
{
    private Course? SelectedCourse { get; set; }
    
    // Specifies the maximum number of courses the user is allowed to take in a term.
    private const int int_max_courses = 6;
    
    // Stores the term this page will list the classes of.  The linter wanted this to be read-only, 
    // because this is only ever set in the constructor.  
    private readonly Term trm_page;

    public CourseList(Term term)
    {
        // Draws the ContentPage's controls. 
        InitializeComponent();

        // Records the term to display.
        trm_page = term;
    }


    protected override async void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();
		
		// Sets the page's title to the term's title.  
        lbl_page_title.Text = trm_page.Title;

		// Sets the page's subtitle to the date range of the term.  
        lbl_term_timeframe.Text = $"{trm_page.StartDate:d}-{trm_page.EndDate:d}";

        // Redraws the CollectionView and clears the selected course.
        await RefreshCourses();
    }


    private async Task RefreshCourses()
    {
    	// Empties the collection view.  
        cv_courses.ClearLogicalChildren();
        
		// Repopulates it with the current course list.          
        cv_courses.ItemsSource = await DB.CoursesInTerm(trm_page.ID);

        // Clears the course selection, otherwise clicking an action without having selected a 
        // course will use whichever course was interacted with the last time this page was 
        // visible.
        SelectedCourse = null;
        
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
        // If user is already taking the maximum allowed number of courses then...
        if (await DB.CoursesInTermCount(trm_page.ID) == int_max_courses)
        {
            // Let the user know why they can't proceed in a MessageBox.
            await DisplayAlert(
                 title: "Maximum workload",
                 message: 	$"You are not allowed to take more than {int_max_courses} classes per " +
                 	      	$"term and you already have {int_max_courses} classes in this term.",
                 cancel: "OK"
             );

            // Avoids further processing.
            return;
        }

        // Creates a nearly empty course object that knows which Term it's associated with.
        Course crs_page = new(trm_page.ID);

        // Passes the course object onto the CourseEdit page to fill in the rest of the 
        // information.
        await Navigation.PushAsync(new CourseEdit(crs_page));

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
            str_item_type: "course",
            int_count: await DB.CoursesInTermCount(trm_page.ID),
            str_selected_title: SelectedCourse?.Title.ToString(),
            bol_confirm: false,
            cp_input: this
            ))
        {

            // Passes the course onto the CourseEdit page to edit the course.
            await Navigation.PushAsync(new CourseEdit(SelectedCourse));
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
            str_item_type: "course",
            int_count: await DB.CoursesInTermCount(trm_page.ID),
            str_selected_title: SelectedCourse?.Title.ToString(),
            bol_confirm: true,
            cp_input: this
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


    private void cv_courses_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Stores the selected course in a page-wide variable.
        SelectedCourse = (Course)cv_courses.SelectedItem;
    }

}
