using CourseTracker.Models;
using CourseTracker.Services;
using Plugin.LocalNotification;
using System.Diagnostics;

namespace CourseTracker.Views;

public partial class CourseEdit : ContentPage
{
// If I made the crs_page property read-only then it wouldn't be able to save your changes.
#pragma warning disable IDE0044

    // Stores the course the page is interacting with.
    private Course crs_page;

    // Stores the state of the course object when the page was first loaded. 
    private Course crs_start;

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

        // If the user is returning here after creating one or more notes then...
        if (trm_course != null)
        {
            // Avoids a crash that only occurs if you're creating a new record and are forced to
            // save it to make notes and then return back to this back after working with notes.
            return;
        }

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
            pkr_status.SelectedItem = crs_page.Status.ToString();
            ent_teacher.Text = crs_page.Teacher.ToString();  
            ent_phone.Text = crs_page.Phone.ToString();
            ent_email.Text = crs_page.Email.ToString();

			// Populates the objective assessment related controls.
            chk_oa.IsChecked = crs_page.OAEnabled;
            ent_oa_title.Text = crs_page.OATitle.ToString();
         
            // Populates the performance assessment related controls.
            chk_pa.IsChecked = crs_page.PAEnabled;
            ent_pa_title.Text = crs_page.PATitle.ToString();
            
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
            crs_page.StartDate = dt_start.Date;

            // Sets the ending date roughly 2 months after the starting date.  
            dt_end = dt_start.AddDays(58);
            
            // Figures out how many days are in the ending month.  
            int_last_day = DateTime.DaysInMonth(dt_end.Year, dt_end.Month);
            
            // Adjusts the end of course to be the last day in that month.  
            dt_end = new DateTime(dt_end.Year, dt_end.Month, int_last_day);

            // Sets the ending date for creating a new course to this unobstructed date.
            crs_page.EndDate = dt_end.Date;

            // Sets the default start and end dates for the objective assessment to the date the
            // class starts.  
            crs_page.OAStartDate = dt_start.Date;
            crs_page.OAEndDate = dt_start.Date;

            // Sets the default start and end dates for the performance assessment to the date the
            // class ends.  
            crs_page.PAStartDate = dt_end.Date;
            crs_page.PAEndDate = dt_end.Date;

        }
        
        // Updates all the course's DatePicker controls with their current values.
		dpr_start.Date = crs_page.StartDate;
		dpr_end.Date = crs_page.EndDate;
		dpr_oa_start.Date = crs_page.OAStartDate;
		dpr_oa_end.Date = crs_page.OAEndDate;
		dpr_pa_start.Date = crs_page.PAStartDate;
		dpr_pa_end.Date = crs_page.PAEndDate;

        // Stores a deep copy of the state of the course object when the page was first loaded. 
        crs_start = new Course(crs_page.ID, crs_page.TermID, crs_page.StartDate, crs_page.EndDate,
            crs_page.Title, crs_page.Status, crs_page.Teacher, crs_page.Phone, crs_page.Email,
            crs_page.OAEnabled, crs_page.OATitle, crs_page.OAStartDate, crs_page.OAEndDate,
            crs_page.PAEnabled, crs_page.PATitle, crs_page.PAStartDate, crs_page.PAEndDate);

        // Places focus on the top and left-most control.
        ent_title.Focus();
    }


    protected override bool OnBackButtonPressed()
    {

        // Prevents the user from leaving the page via keyboard shortcut or right-clicking.  This 
        // is necessary to force them to click [Save], [Cancel], or [Notes], all of which prevent 
        // data loss.   
        return true;

    }


    private async void btn_notes_clicked(object sender, EventArgs e)
    {
        // If the active course has never been saved then...
        if (crs_page.ID == 0)
        {
            // Let's the user know they need to save the course first.  If they want to save the
            // course then...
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
    /// Updates the page's course object with the values from each control on the page.  This helps 
    /// the Edit Course page determine whether or not to prompt the user about unsaved changes 
    /// before leaving the page.  It's also used by save_course() to acquire the user’s input.
    /// </summary>
    private void save_state()
    {
        // Stores the updated course object's properties from all of the controls on the page. 
        crs_page.Title = ent_title.Text; 
        crs_page.StartDate = dpr_start.Date;
        crs_page.EndDate = dpr_end.Date;

// There's no need for this warning, because I'm deliberately saving an empty string if no item is 
// selected.
#nullable disable

        // If an item selected it stores the text of the selected item, otherwise it stores an 
        // empty string.
        crs_page.Status = pkr_status.SelectedItem != null ? pkr_status.SelectedItem.ToString() : "";
        
#nullable enable

        crs_page.Teacher = ent_teacher.Text;
        crs_page.Phone = ent_phone.Text;
        crs_page.Email = ent_email.Text;
        crs_page.OAEnabled = chk_oa.IsChecked;
        crs_page.OATitle = ent_oa_title.Text;
        crs_page.OAStartDate = dpr_oa_start.Date;
        crs_page.OAEndDate = dpr_oa_end.Date;
        crs_page.PAEnabled = chk_pa.IsChecked;
        crs_page.PATitle = ent_pa_title.Text;
        crs_page.PAStartDate = dpr_pa_start.Date;
        crs_page.PAEndDate = dpr_pa_end.Date;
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
        // Please note the Assessment titles are only verified if they've been enabled via their
        // checkboxes.
        if (await App.FieldEmpty(ent_title, ent_title.Text, "title", "course", this)
            || await App.FieldEmpty(pkr_status, pkr_status.SelectedItem?.ToString(), "status",
                                    "course", this)
            || await App.FieldEmpty(ent_teacher, ent_teacher.Text, "name", "course", this)
            || await App.FieldEmpty(ent_phone, ent_phone.Text, "phone", "course", this)
            || await App.FieldEmpty(ent_email, ent_email.Text, "email", "course", this)
            || (chk_oa.IsChecked
                && await App.FieldEmpty(ent_oa_title, ent_oa_title.Text,
                                        "objective assessment title", "course", this))
            || (chk_pa.IsChecked
                && await App.FieldEmpty(ent_pa_title, ent_pa_title.Text,
                                        "performance assessment title", "course", this))
        )
        {
            // Avoids saving an incomplete course record.  Let's the caller know the save process
            // didn't complete sucessfully.
            return false;
        }

        // Updates the page's course object with the values from each control on the page.
        save_state();

        // OnAppearing() already made sure that trm_course is populated.  So there's no need for 
        // Visual Studio to warn that trm_course value might be null.  
#nullable disable
        // Displays an error message if the course is scheduled outside of the term's timeframe and
        // then...
        if (await App.ChildTimeframeInvalid("term", trm_course.StartDate, trm_course.EndDate, 
                                                  "course", dpr_start, dpr_end, this))
        {
            // Avoids saving an invalid course record. Let's the caller know the save process 
            // didn't complete sucessfully.
            return false;
        }
#nullable enable

        // If either the of the assessment timeframes are enabled and their timeframe is outside
        // of the course's timeframe then...
        if ((chk_oa.IsChecked 
                && await App.ChildTimeframeInvalid("course", crs_page.StartDate, crs_page.EndDate,
                                                    "objective assessment", dpr_oa_start,
                                                    dpr_oa_end, this))
            || (chk_pa.IsChecked 
                && await App.ChildTimeframeInvalid("course", crs_page.StartDate, crs_page.EndDate,
                                                     "performance assessment", dpr_pa_start, 
                                                     dpr_pa_end, this)))
        {
            // Avoids saving a course with an invalid assessment timeframe.  Let's the caller know
            // the save process didn't complete sucessfully.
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
        	
            // Schedules a notification for the course's start date.  
            await PostNotification(
                str_title: "Course Starting",
                str_message: $"Your {crs_page.Title} course starts today ({crs_page.StartDate:d}).",
                dt_input: crs_page.StartDate
            );

            // Schedules a notification for the course's end date.  
            await PostNotification(
                str_title: "Course Ending",
                str_message: $"Your {crs_page.Title} course is due today ({crs_page.EndDate:d}).",
                dt_input: crs_page.EndDate
            );

            // If the objective assessment is enabled then...
            if (chk_oa.IsChecked)
            { 

               // Schedules a notification for the objective assessment's start date.  
               await PostNotification(
                    str_title: "Objective Assessment Starting",
                    str_message:    $"Your {crs_page.Title} objective assessment " +
                                    $"\"{crs_page.OATitle}\" starts today " +
                                    $"({crs_page.OAStartDate:d}).",
                    dt_input: crs_page.OAStartDate
                );

                // Schedules a notification for the objective assessment's start date.  
                await PostNotification(
                    str_title: "Objective Assessment Due",
                    str_message: $"Your {crs_page.Title} objective assessment " +
                                 $"\"{crs_page.OATitle}\" is due today " +
                                 $"({crs_page.OAEndDate:d}).",
                    dt_input: crs_page.OAEndDate
                );
            }

            // If the performance assessment is enabled then...
            if (chk_pa.IsChecked)
            {

                // Schedules a notification for the performance assessment's start date.  
                await PostNotification(
                    str_title: "Performance Assessment Starting",
                    str_message: $"Your {crs_page.Title} performance assessment " +
                                 $"\"{crs_page.PATitle}\" starts today " +
                                 $"({crs_page.PAStartDate:d}).",
                    dt_input: crs_page.PAStartDate
                 );

                // Schedules a notification for the performance assessment's start date.  
                await PostNotification(
                    str_title: "Performance Assessment Due",
                    str_message: $"Your {crs_page.Title} performance assessment " +
                                 $"\"{crs_page.PATitle}\" is due today " +
                                 $"({crs_page.PAEndDate:d}).",
                    dt_input: crs_page.PAEndDate
                );
            }

            // Updates the ID of the course object.
            crs_page.ID = await DB.LastInsertID();

            // Updates the starting course object with the values from the last time it was saved
            // (just now).
            crs_start = await DB.CourseByID(crs_page.ID);
            
            // Let's the caller know the save operation completed successfully.
            return true;
        }
    }


    private async void btn_cancel_clicked(object sender, EventArgs e)
    {
        // Allows the user leave this page without saving any changes.
        bool bol_leave = false;

        // Updates the page's course object with the values from each control on the page.
        save_state();

        // If the course hasn't been modified since the last time it was saved then...
        if (crs_page.Equals(crs_start))
        {
            // Allows the user to leave this page without being prompted.
            bol_leave = true;
        }

        // If the course has unsaved changes then...
        else
        {
            // Asks the user if they want to discard their changes in a Yes/ No dialog, only 
            // storing true if they click [Yes].
            bol_leave = await App.DiscardChanges("course", this);
        }

        // If the user is allowed to leave this page then...
        if (bol_leave)
        {
            // Goes back to the Terms List page (main page), discarding any changes.
            await Navigation.PopAsync();
        }
    }
    

    /// <summary>
    /// Queues a notification on an Android device.  No other platforms are supported at this time.
    /// </summary>
    /// <param name="str_title">The notification's title.</param>
    /// <param name="str_message">The notification's message body.</param>
    /// <param name="dt_input">Determines when to display the notification.  Null or today are 
    /// displayed immediately, dates in the past are never displayed, and future dates display on 
    /// that date.</param>
    private static async Task PostNotification(string str_title, string str_message, 
                                                DateTime? dt_input)
    {
        // If the input date is null then...
        if (dt_input != null)
        {
            // If the event is in the past then...
            if (DateTime.Today > dt_input)
            {
                // If the date is in the past then don't post a notification, because it's 
                // irrelevant.
                return;
            }

            // If the event starts today then...
            else if (DateTime.Today == dt_input)
            {
                // Removes the notification time parameter so the notification will appear
                // immediately.
                dt_input = null;
            }
        }

        // If this app doesn't have permission to post notifications then...
        if (await LocalNotificationCenter.Current.AreNotificationsEnabled() == false)
        {
            // Requests permission to post notifications.
            await LocalNotificationCenter.Current.RequestNotificationPermission();
        }

        // Increments the notification ID so that each notification is unique.  If the ID's aren't 
        // unique the last notification will overwrite the previous one.  
        App.int_notification_id++;

        // Creates a notification request to be sent to the user.
        NotificationRequest notification = new()
        {
            // Specifies the notification's title and message body.
            Title = str_title,
            Description = str_message,

            // This value must be unique or new notifications will overwrite old ones.
            NotificationId = App.int_notification_id,

            // This functionality is only supported on Android devices.
            Android =
            {
                // Specifies a small black and white outline notification icon that appears at the 
                // top of the android interface next to the clock (think Wi-Fi symbol or cellular 
                // signal bars).
                IconSmallName =
                {
                	// References this file: 
                	// "\Platforms\Android\Resources\drawable\noto_graduation_cap.svg"
                    ResourceName = "noto_graduation_cap",
                },

                // Specifies a large color icon that is displayed in the individual notifications.
                IconLargeName =
                {
                	// References this file: 
                	// "\Platforms\Android\Resources\drawable\noto_graduation_cap.svg"
                    ResourceName = "noto_graduation_cap",
                }
            }

        };

        // If the notification is supposed to be displayed on a future date then...
        if (dt_input != null)
        {
            // Updates the schedule property of the notification.
            notification.Schedule = new NotificationRequestSchedule
            {
                // Sets the notification's delivery time to the future date.
                NotifyTime = dt_input.Value
            };
        }

        // Queues the notification, which may or may not be instantaneous.
        await LocalNotificationCenter.Current.Show(notification);

    }


    private void chk_pa_checkedchanged(object sender, CheckedChangedEventArgs e)
    {

        // Enables or disables the performance assessment's controls based on its parent checkbox.
        ent_pa_title.IsEnabled = chk_pa.IsChecked;
        dpr_pa_start.IsEnabled = chk_pa.IsChecked;
        dpr_pa_end.IsEnabled = chk_pa.IsChecked;
        
    }


    private void chk_oa_checkedchanged(object sender, CheckedChangedEventArgs e)
    {
        // Enables or disables the objective assessment's controls based on its parent checkbox.
        ent_oa_title.IsEnabled = chk_oa.IsChecked;
        dpr_oa_start.IsEnabled = chk_oa.IsChecked;
        dpr_oa_end.IsEnabled = chk_oa.IsChecked;
        
    }
}