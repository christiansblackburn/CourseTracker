using TermPlanner.Models;
using TermPlanner.Services;

namespace TermPlanner.Views;

public partial class CourseEdit : ContentPage
{

    // Stores the course the page is interacting with.
    private Course? crs_page;

    // Stores the course the page is interacting with.
    private Term? trm_course;

    public CourseEdit(Course? _course)
	{

        // Draws the controls from the XAML page. 
        InitializeComponent();

        // Records the input course in a document-wide variable so other blocks can view it.  
        crs_page = _course;

    }

	/// <summary>This sets the default values for controls or loads in the current values if the 
	/// user is editing a pre-existing course.
	/// </summary>
    protected async override void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();

        // Determines which term is associated with the course being added or edited.
        trm_course = await DB.TermByID(crs_page.TermID);

        // Stores the possible values for the status picker.  
        string[] str_statuses = ["plan to take", "in progress", "completed", "dropped"];

        // Makes sure the picker tool contains options.
        p_status.ItemsSource = str_statuses;

        // If the user is editing a course then...
        if (crs_page.ID != 0)
        {
            // Sets the page's title.
            lbl_page_title.Text = "Edit Course";

        	// Updates the onscreen controls with the values for the course being edited.
            ent_title.Text = crs_page.Title.ToString();
            dtp_start.Date = crs_page.StartDate;
            dtp_end.Date = crs_page.EndDate;
            p_status.SelectedItem = crs_page.Status.ToString();
            ent_teacher.Text = crs_page.Teacher.ToString();  
            ent_phone.Text = crs_page.Phone.ToString();
            ent_email.Text = crs_page.Email.ToString();
            ent_oa_title.Text = crs_page.OATitle.ToString();
            dtp_oa_start.Date = crs_page.OAStartDate;
            dtp_oa_end.Date = crs_page.OAEndDate;
            ent_pa_title.Text = crs_page.PATitle.ToString();
            dtp_pa_start.Date = crs_page.PAStartDate;
            dtp_pa_end.Date = crs_page.PAEndDate;
        }

        // If the user is creating a new course then...
        else
        {
            // Sets the page's title.
            lbl_page_title.Text = "Add Course";

            // Stores the start date of the course.
            DateTime dt_start = trm_course.StartDate;

            // Stores the default end date for the new course.  
            DateTime dt_end;
            
            // Stores the day number of the last day in a given month.  
            int int_last_day;

            // Sets the starting date for creating a new course.
            dtp_start.Date = dt_start.Date;

            // Sets the ending date roughly 2 months after the starting date.  
            dt_end = dt_start.AddDays(58);
            
            // Figures out how many days are in the ending month.  
            int_last_day = DateTime.DaysInMonth(dt_end.Year, dt_end.Month);
            
            // Adjusts the end of course to be the last day in that month.  
            dt_end = new DateTime(dt_end.Year, dt_end.Month, int_last_day);

            // Sets the ending date for creating a new course to this unobstructed date.
            dtp_end.Date = dt_end.Date;
        }
        
        // Places focus on the top and left-most control.
        ent_title.Focus();
    }


    private void btn_notes_clicked(object sender, EventArgs e)
    {
        // TODO write code to pass the selected course on to the notes page.  
        throw new NotImplementedException();
    }


    private async void btn_save_clicked(object sender, EventArgs e)
    {
        // Stores any error message returned by the save process.
        string str_error = "";

        // Stores the updated course object's properties from the controls.  
        crs_page.StartDate = dtp_start.Date;
        crs_page.EndDate = dtp_end.Date;
        crs_page.Title = ent_title.Text;
        crs_page.Status = p_status.SelectedItem?.ToString();
        crs_page.Teacher = ent_teacher.Text;
        crs_page.Phone = ent_phone.Text;
        crs_page.Email = ent_email.Text;
        crs_page.OATitle = ent_oa_title.Text;
        crs_page.OAStartDate = dtp_oa_start.Date;
        crs_page.OAEndDate = dtp_oa_end.Date;
        crs_page.PATitle = ent_pa_title.Text;
        crs_page.PAStartDate = dtp_pa_start.Date;
        crs_page.PAEndDate = dtp_pa_end.Date;

        // If the user failed to enter a title then...
        if (String.IsNullOrEmpty(crs_page.Title.ToString()))
        {
            // Let's the user know they need to correct their input.
            await DisplayAlert(
                title: "Invalid Title",
                message: "The course's title is empty.  Would you please specify a title and try again?",
                cancel: "OK"
            );

            // Places focus on the title field so the user can easily enter a title.
            ent_title.Focus();

            // Avoids saving the invalid course.
            return;
        }

        // If the Term starts after it ends then...
        if (crs_page.StartDate > crs_page.EndDate)
        {
            // Let's the user know they need to correct their input.
            await DisplayAlert(
                title: "Invalid Timeframe",
                message: "The course's start date is after the course's end date.  Would you please " +
                         "confirm the start and end dates and try again?",
                cancel: "OK"
            );

            // Places focus on the start DateTimePicker so the user can easily correct the date range.
            dtp_start.Focus();

            // Avoids saving the invalid course.
            return;
        }

        // Saves the course data and stores any error messages that might be returned.    
        str_error = await DB.CourseSaveIssue(crs_page);

        // If something went wrong with the save process then...
        if (str_error != "")
        {
            // Let's the user know what went wrong with saving their course record.
            await DisplayAlert(
                title: "Issue saving",
                message: str_error,
                cancel: "OK"
            );
        }

        // If the save operation completed successfully then...
        else
        { 
            // Goes back to the Terms List page (main page).
            await Navigation.PopAsync();
        }
    }


    private async void btn_cancel_clicked(object sender, EventArgs e)
    {
        // Asks the user if they want to discard their changes storing the answer as a boolean
        // (true = Yes).  
        bool discard = await DisplayAlert(
            title: "Discard course changes?", 
            message: "Are you sure you want to discard any changes you made to the course?",
            accept: "Yes",
            cancel: "No"
        );

        // If the user wants to discard their changes then...
        if (discard)
        {
            // Goes back to the Terms List page (main page), discarding any changes.
            await Navigation.PopAsync();
        }
    }
}