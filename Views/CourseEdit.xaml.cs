using TermPlanner.Models;
using TermPlanner.Services;

namespace TermPlanner.Views;

public partial class CourseEdit : ContentPage
{
// If I made the crs_page property read-only then it wouldn't be able to save your changes.
#pragma warning disable IDE0044

    // Stores the course the page is interacting with.
    private Course crs_page;

#pragma warning restore IDE0044

    // Stores the course the page is interacting with.
    private Term? trm_course;

    public CourseEdit(Course course)
	{

        // Draws the controls from the XAML page. 
        InitializeComponent();

        // Records the input course in a document-wide variable so other blocks can view it.  
        crs_page = course;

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
        pkr_status.ItemsSource = str_statuses;

        // If the user is editing a course then...
        if (crs_page.ID != 0)
        {
            // Sets the page's title.
            lbl_page_title.Text = "Edit Course";

        	// Updates the onscreen controls with the values for the course being edited.
            ent_title.Text = crs_page.Title.ToString();
            dpr_start.Date = crs_page.StartDate;
            dpr_end.Date = crs_page.EndDate;
            pkr_status.SelectedItem = crs_page.Status.ToString();
            ent_teacher.Text = crs_page.Teacher.ToString();  
            ent_phone.Text = crs_page.Phone.ToString();
            ent_email.Text = crs_page.Email.ToString();
            ent_oa_title.Text = crs_page.OATitle.ToString();
            dpr_oa_start.Date = crs_page.OAStartDate;
            dpr_oa_end.Date = crs_page.OAEndDate;
            ent_pa_title.Text = crs_page.PATitle.ToString();
            dpr_pa_start.Date = crs_page.PAStartDate;
            dpr_pa_end.Date = crs_page.PAEndDate;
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
            dpr_start.Date = dt_start.Date;

            // Sets the ending date roughly 2 months after the starting date.  
            dt_end = dt_start.AddDays(58);
            
            // Figures out how many days are in the ending month.  
            int_last_day = DateTime.DaysInMonth(dt_end.Year, dt_end.Month);
            
            // Adjusts the end of course to be the last day in that month.  
            dt_end = new DateTime(dt_end.Year, dt_end.Month, int_last_day);

            // Sets the ending date for creating a new course to this unobstructed date.
            dpr_end.Date = dt_end.Date;

            // Sets the default start and end dates for the objective assessment to the date the
            // class starts.  
            dpr_oa_start.Date = dt_start.Date;
            dpr_oa_end.Date = dt_start.Date;

            // Sets the default start and end dates for the performance assessment to the date the
            // class ends.  
            dpr_pa_start.Date = dt_end.Date;
            dpr_pa_end.Date = dt_end.Date;

        }
        
        // Places focus on the top and left-most control.
        ent_title.Focus();
    }


    private async void btn_notes_clicked(object sender, EventArgs e)
    {
        // If the active course has never been saved then...
        if (crs_page.ID == 0)
        {
            // Let's the user know they need to save the course first.  If they want to save the course then...
           if (await DisplayAlert(
                title: "Save First?",
                message: "You must save the course before creating any notes.  Are you ready to " +
                        "save this course?",
                accept: "Yes",
                cancel: "No"
            ))
            {
                // Tries to save the course, but if there was an issue saving then...
                if (await save_course() == false)
                {
                    // Avoids showing the notes.
                    return;
                }
            }
            
           // if the user doesn't want to save the course yet then...
           else
            {
                // Avoids saving and showing the notes.
                return;
            }
        }
        
        // At this point this course is saved and has an ID which is necessary to associate the 
        // course's notes.

        // Navigates to the Notes List page for the current course.
        await Navigation.PushAsync(new NoteList(crs_page));
      
    }


    /// <summary>This displays an error message if the input field hasn't been populated by the 
    /// user.  It also sets focus on that control.
    /// </summary>
    /// <param name="obj_control">The control to set focus on when empty.</param>
    /// <param name="str_value">The text value the user entered or selected.</param>
    /// <param name="str_field_name">A user-friendly name for the field.</param>
    /// <returns>Returns true if a field hasn't been populated with a value.</returns>
        private async Task<bool> FieldEmpty(object obj_control, string? str_value, 
                                        string str_field_name)
    {

        // If the user failed to enter a value then...
        if (String.IsNullOrEmpty(str_value))
        {
            // Let's the user know they need to correct their input.  
            await DisplayAlert(
                title: $"{App.TitleCase(str_field_name)} Unspecified",
                message: $"The course's {str_field_name} is empty.  Would you please specify a " +
                        $"{str_field_name} and try again?",
                cancel: "OK"
            );

        // If the input control is an Entry (TextBox) then...
            if (obj_control is Entry ent_input)
        {
			// Places focus on the field so the user can easily enter a value.
			ent_input.Focus();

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
            throw new Exception("Unsupported input control type:\n" +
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


    /// <summary>
    /// This displays an error message and sets focus on the starting DatePicker control if the 
    /// incoming start date is after the end date.
    /// </summary>
    /// <param name="dpr_start">The starting date picker control.</param>
    /// <param name="dpr_end">The ending date picker control.</param>
    /// <param name="str_desc">A user friendly name for the timeframe being evaluated.</param>
    /// <returns>Returns true if the start date is after the end date.</returns>
    private async Task<bool> StartAfterEnd(DatePicker dpr_start, DatePicker dpr_end, 
                                           string str_desc)
    {
        // If the Term starts after it ends then...
        if (dpr_start.Date > dpr_end.Date)
        {
            // Let's the user know they need to correct their input.
            await DisplayAlert(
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
    /// This displays an error message if the assessment's start date is before the course's start 
    /// date or the end date is after the course's end date.  There is no need to ensure the start 
    /// date is after the course ends, because StartAfterEnd() runs first and takes care of that 
    /// possibility.  
    /// </summary>
    /// <param name="course">The course the assessment is part of.</param>
    /// <param name="dpr_start">The starting date picker control.</param>
    /// <param name="dpr_end">The ending date picker control.</param>
    /// <param name="str_desc">A user friendly name for the timeframe being evaluated.</param>
    /// <returns> 
    /// Returns true if the start date is before the course starts or the end date is after the 
    /// course ends.
    /// </returns>
    private async Task<bool> AssessmentDateInvalid(Course course, DatePicker dpr_start, 
                                                   DatePicker dpr_end, string str_desc)
    {

        // If the assessement's start date is before the course's start date or the assessment's
        // end date is after the course's end date then...
        if ((dpr_start.Date < course.StartDate) || (dpr_end.Date > course.EndDate))
        {
            // Let's the user know they need to correct their input.
            await DisplayAlert(
                title: $"{App.TitleCase(str_desc)} Timeframe Invalid",
                message: $"The {str_desc}'s timeframe is invalid.  Either its start date " +
                         $"({dpr_start.Date:d}) is before the course's start date " +
                         $"({course.StartDate:d}) or the end date ({dpr_end.Date:d}) is after " +
                         $"the course's end date ({course.EndDate:d}).  Would you please " +
                         "confirm the start and end dates and try again?",
                cancel: "OK"
            );

            // Places focus on the starting DateTimePicker so the user can easily correct the date
            // range.
            dpr_start.Focus();

            // Let's the caller know the assessment's timeframe is invalid.
            return true;
        }
            
        // Let's the caller know the assessment's timeframe is valid.
        return false;
    }


    /// <summary>
    /// If the course date range is outside of the term date range this will display an appropriate 
    /// error message.  There is no need to prevent the start date from being after the term ends, 
    /// or the end date from being before the term starts because StartAfterEnd() runs first and 
    /// eliminates those possibilities.  
    /// </summary>
    /// <param name="course">The course object to check the dates of.</param>
    /// <param name="dpr_focus">The DatePicker to set focus on if the timeframe is invalid.</param>
    /// <returns>Returns true if the course's timeframe is invalid.</returns>
    public async Task<bool> CourseDatesInvalid(Course course, DatePicker dpr_focus)
    {

        // If the course start date is before the term starts or the end date is after the term 
        // ends then...
        if (course.StartDate < trm_course.StartDate || course.EndDate > trm_course.EndDate)
        {
           
            // Describes the reason saving isn't possible (the ":d" below makes sure only 
            // the date is displayed from the DateTime properties).   
            await DisplayAlert(
                title: "Invalid Timeframe",
                message: "The course you're trying to save isn't within the term's start " +
                    $"({trm_course.StartDate:d}) and or end dates ({trm_course.EndDate:d}).  " +
                    $"Would you please adjust your course's start ({course.StartDate:d}) and or " +
                    $"end dates ({course.EndDate:d}) and try again?",
                 cancel: "OK"
            );

            // Places focus on the DateTimePicker so the user can easily correct the date range.
            dpr_focus.Focus();

            // Let's the caller know the course's timeframe is invalid.
            return true;
        }

        // I've taken a 1-day course in Gerontology at a junior college so I'm not preventing
        // courses that start and end on the same day.  

        // Let's the caller know the course's timeframe is acceptable.  
        return false;
    }


    private async void btn_save_clicked(object sender, EventArgs e)
    {
        // If the course was saved successfully then...
        if (await save_course())
        { 
            // Goes back to the Course List page.
            await Navigation.PopAsync();
        }
    }


    /// <summary>
    ///  This attempts to save the course. However, if there are any issues with the user's input 
    ///  the user is notified and the process ends prematurely.  If there are no observable issues
    ///  with the data then it tries to save the record. 
    /// </summary>
    /// <returns>
    /// Returns true only if there were no issues with the user's input and it saved successfully.
    /// </returns>
    private async Task<bool> save_course()
    {
        // Stores any error message returned by the save process.
        string str_error;

        // If any of these fields haven't been populated, the user sees a warning message, focus is
        // placed on the offending field, and then...
        if (await FieldEmpty(ent_title, ent_title.Text, "title")
            || await FieldEmpty(pkr_status, pkr_status.SelectedItem?.ToString(), "status")
            || await FieldEmpty(ent_teacher, ent_teacher.Text, "teacher")
            || await FieldEmpty(ent_phone, ent_phone.Text, "phone")
            || await FieldEmpty(ent_email, ent_email.Text, "email")
            || await FieldEmpty(ent_oa_title, ent_oa_title.Text, "objective assessment title")
            || await FieldEmpty(ent_pa_title, ent_pa_title.Text, "performance assessment title")
        )
        {
            // Avoids saving an incomplete course record.  Let's the caller know the save process
            // didn't complete sucessfully.
            return false;
        }

        // Stores the updated course object's properties from the controls.  
        crs_page.StartDate = dpr_start.Date;
        crs_page.EndDate = dpr_end.Date;
        crs_page.Title = ent_title.Text;
        crs_page.Status = pkr_status.SelectedItem.ToString();
        crs_page.Teacher = ent_teacher.Text;
        crs_page.Phone = ent_phone.Text;
        crs_page.Email = ent_email.Text;
        crs_page.OATitle = ent_oa_title.Text;
        crs_page.OAStartDate = dpr_oa_start.Date;
        crs_page.OAEndDate = dpr_oa_end.Date;
        crs_page.PATitle = ent_pa_title.Text;
        crs_page.PAStartDate = dpr_pa_start.Date;
        crs_page.PAEndDate = dpr_pa_end.Date;

        // If input timeframe starts after it ends, the user sees a warning message, focus is 
        // placed on the starting date picker control, and then...
        if (await StartAfterEnd(dpr_start, dpr_end, "course")
            || await StartAfterEnd(dpr_oa_start, dpr_oa_end, "objective assessment")
            || await StartAfterEnd(dpr_pa_start, dpr_pa_end, "performance assessment")
            )
        {
            // Avoids saving an incomplete course record.  Let's the caller know the save process
            // didn't complete sucessfully.
            return false;
        }

        // If either the of the assessment timeframes are outside of the course's timeframe then...
        if (await AssessmentDateInvalid(crs_page, dpr_oa_start,
                                        dpr_oa_end, "objective assessment")
            || await AssessmentDateInvalid(crs_page, dpr_pa_start,
                                        dpr_pa_end, "performance assessment"))
        {
            // Avoids saving a course with an invalid assessment timeframe.  Let's the caller know
            // the save process didn't complete sucessfully.
            return false;
        }

        // Displays an error message if the course's scheduled outside of the term's timeframe and 
        // then...
        if (await CourseDatesInvalid(crs_page, dpr_start))
        {
            // Avoids saving an invalid course record. Let's the caller know the save process 
            // didn't complete sucessfully.
            return false;
        }

		// I was making sure that the objective assessment occurred before on the start date of the 
		// performance assessment, but I can think of plenty of scenarios where you would start a 
		// bigger final project at the start of a course and have some intermediary assessment in 
		// the middle.  
		
        // Saves the course data and stores any error messages that might be returned.    
        str_error = await DB.CourseSaveIssue(crs_page);

        // If something went wrong with the save process then...
        if (String.IsNullOrEmpty(str_error) == false)
        {
            // Let's the user know what went wrong with saving their course record.
            await DisplayAlert(
                title: "Issue saving",
                message: str_error,
                cancel: "OK"
            );

            // Let's the caller know the save process didn't complete sucessfully.
            return false;
        }

        // If save process was successful then...
        else
        { 
        	// TODO queue notifications for the revised assessement.  
        	
            // Let's the caller know the save operation completed successfully.
            return true;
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