using System.Runtime.CompilerServices;
using CourseTracker.Models;
using CourseTracker.Services;

namespace CourseTracker.Views;

public partial class TermEdit : ContentPage
{
	// Stores the term the page is interacting with.
	private Term trm_page;

    // Stores the starting state of the term before its modified using on screen controls.
    private Term trm_start;

	public TermEdit(Term? _term)
	{
        // Draws the ContentPage's controls. 
        InitializeComponent();

		// Records the input term in a document-wide variable so other blocks can view it.  
        trm_page = _term;

        // If the user is creating a new term (the variable is null) make sure it's an empty term
        // object.
        trm_page ??= new Term();

    }

    /// <summary>This sets the default values for controls or loads in the current values if the 
    /// user is editing a pre-existing term.
    /// </summary>
    protected async override void OnAppearing()
    {
        // Runs everything that would normally occur in OnAppearing
        base.OnAppearing();

        // If the user is editing a record then...
        if (trm_page != null)
        {
            // Sets the page's title.
            lbl_page_title.Text = "Edit Term";

        }

        // If the user is creating a new record then...
        else
        {
            // Sets the page's title.
            lbl_page_title.Text = "Add Term";

            // Determines the end of the futuremost term in the terms table.  
            DateTime dt_start = await DB.TermMaxDate();

			// Stores the default end date for the new term.  
            DateTime dt_end;
            
            // Stores the day number of the last day in a given month.  
            int int_last_day;

            // Adds one day onto that date.  
            dt_start = dt_start.AddDays(1);

            // Sets the starting date for creating a new term to this unobstructed date.
            trm_page.StartDate = dt_start.Date;

            // Sets the ending date roughly 6 months after the starting date.  
            dt_end = dt_start.AddDays(180);
            
            // Figures out how many days are in the ending month.  
            int_last_day = DateTime.DaysInMonth(dt_end.Year, dt_end.Month);
            
            // Adjusts the end of term to be the last day in that month.  
            dt_end = new DateTime(dt_end.Year, dt_end.Month, int_last_day);

            // Sets the ending date for creating a new term to this unobstructed date.
            trm_page.EndDate = dt_end.Date;
        }

        // Updates the onscreen controls with the values for the term being edited.
        ent_title.Text = trm_page.Title.ToString();
        dpr_start.Date = trm_page.StartDate;
        dpr_end.Date = trm_page.EndDate;

        // Makes a copy of the term's starting values for comparison when the user tries to leave
        // the page.
        trm_start = new Term
        {
            ID = trm_page.ID,
            StartDate = trm_page.StartDate,
            EndDate = trm_page.EndDate,
            Title = trm_page.Title
        };

        // Places focus on the top and left-most control.
        ent_title.Focus();
    }


    protected override bool OnBackButtonPressed()
    {

        // Prevents the user from leaving the page via keyboard shortcut or right-clicking.  This 
        // is necessary to force them to click either [Save] or [Cancel], both of which prevent 
        // data loss.    
        return true;

    }


    private async void btn_save_clicked(object sender, EventArgs e)
    {
        // Stores any error message returned by the save process.
        string str_error = "";

        // If the title field is empty then...
        if (await App.FieldEmpty(ent_title, ent_title.Text, "title", "term", this))
        {
            // Avoids saving the invalid term.
            return;
        }

        // If input timeframe starts after it ends, the user sees a warning message, focus is 
        // placed on the starting date picker control, and then...
        if (await App.StartAfterEnd(dpr_start, dpr_end, "course", this))
        {
            // Avoids saving an incomplete term record. 
            return;
        }

        // Saves the current values in the onscreen controls to the page's term object.
        save_state();

        // If the Term is 1 day long then...
        if (trm_page.StartDate == trm_page.EndDate)
        {
            // Let's the user know they need to correct their input.
            await DisplayAlert(
                title: "Invalid Timeframe",
                message: "The term's start and end dates are the same.  Would you please confirm " +
                            "the start and end dates and try again?",
                cancel: "OK"
            );

            // Places focus on the start DateTimePicker so the user can easily correct the date range.
            dpr_start.Focus();

            // Avoids saving the invalid term.
            return;
        }

        // Saves the term data and stores any error messages that might be returned.    
        str_error = await DB.TermSaveIssue(trm_page);

        // If something went wrong with the save process then...
        if (str_error != "")
        {
            // Let's the user know what went wrong with saving their term record.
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
        // Determines whether not the user is allowed to leave the page without saving.
        bool bol_leave = false;

        // Saves the current values in the onscreen controls to the page's term object.
        save_state();

        // If there aren't any unsaved modifications to the term then...
        if (trm_page.Equals(trm_start))
        {
            // Allows the user to leave the page without any prompts.  
            bol_leave = true;
        }

        // If there are unsaved modifications to the term then...
        else
        {
            // Asks the user if they want to leave without saving their changes and if they click
            // [Yes] this stores true.
            bol_leave = await App.DiscardChanges("term", this);
        }

        // If the user is allowed or opted to leave then...
        if (bol_leave)
        {
            
            // Goes back to the Terms List page (main page), discarding any changes.
            await Navigation.PopAsync();
        }
    }


    /// <summary>
    /// Saves the current values in the onscreen controls to the page's term object.
    /// </summary>
    private void save_state()
    {
        // Saves the current values in the onscreen controls to the term object.
        trm_page.Title = ent_title.Text;
        trm_page.StartDate = dpr_start.Date;
        trm_page.EndDate = dpr_end.Date;
    }
}