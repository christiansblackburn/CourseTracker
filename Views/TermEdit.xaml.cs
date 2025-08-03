using System.Runtime.CompilerServices;
using TermPlanner.Models;
using TermPlanner.Services;

namespace TermPlanner.Views;

public partial class TermEdit : ContentPage
{
	// Stores the term the page is interacting with.
	private Term? trm_page;
	
	public TermEdit(Term? _term)
	{
		InitializeComponent();

		// Records the input term in a document-wide variable so other blocks can view it.  
        trm_page = _term;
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
            lbl_page_title.Text = "Academic Calendar: Edit Term";

        	// Updates the onscreen controls with the values form the term being edited.
            ent_title.Text = trm_page.Title.ToString();
            dtp_start.Date = trm_page.StartDate;
            dtp_end.Date = trm_page.EndDate;
        }

        // If the user is creating a new record then...
        else
        {
            // Sets the page's title.
            lbl_page_title.Text = "Academic Calendar: Add Term";

            // Determines the end of the futuremost term in the terms table.  
            DateTime dt_start = await DB.TermMaxDate();

			// Stores the default end date for the new term.  
            DateTime dt_end;
            
            // Stores the day number of the last day in a given month.  
            int int_last_day;

            // Adds one day onto that date.  
            dt_start = dt_start.AddDays(1);

            // Sets the starting date for creating a new term to this unobstructed date.
            dtp_start.Date = dt_start.Date;

            // Sets the ending date roughly 6 months after the starting date.  
            dt_end = dt_start.AddDays(180);
            
            // Figures out how many days are in the ending month.  
            int_last_day = DateTime.DaysInMonth(dt_end.Year, dt_end.Month);
            
            // Adjusts the end of term to be the last day in that month.  
            dt_end = new DateTime(dt_end.Year, dt_end.Month, int_last_day);

            // Sets the ending date for creating a new term to this unobstructed date.
            dtp_end.Date = dt_end.Date;
        }
        
        // Places focus on the top and left-most control.
        ent_title.Focus();
    }


    private async void btn_save_clicked(object sender, EventArgs e)
    {
        // Stores any error message returned by the save process.
        string str_error = "";

        // If the user is adding a new term (the term will be null if the user has never saved 
        // before otherwise it'll have an ID of zero) then...
        if (trm_page == null || trm_page.ID == 0)
        {
            // Creates a new term object using the data the user entered.  
            trm_page = new(
                StartDate: dtp_start.Date,
                EndDate: dtp_end.Date,
                Title: ent_title.Text
            );
        }

        // If the user is editing an old term then...
        else
        {
            // Stores the updated term object's properties from the controls.  
            trm_page.StartDate = dtp_start.Date;
            trm_page.EndDate = dtp_end.Date;
            trm_page.Title = ent_title.Text;
        }

        // If the user failed to enter a title then...
        if (String.IsNullOrEmpty(trm_page.Title.ToString()))
        {
            // Let's the user know they need to correct their input.
            await DisplayAlert(
                title: "Invalid Title",
                message: "The term's title is empty.  Would you please specify a title and try again?",
                cancel: "OK"
            );

            // Places focus on the title field so the user can easily enter a title.
            ent_title.Focus();

            // Avoids saving the invalid term.
            return;
        }

        // If the Term starts after it ends then...
        if (trm_page.StartDate > trm_page.EndDate)
        {
            // Let's the user know they need to correct their input.
            await DisplayAlert(
                title: "Invalid Timeframe",
                message: "The term's start date is after the term's end date.  Would you please " +
                         "confirm the start and end dates and try again?",
                cancel: "OK"
            );

            // Places focus on the start DateTimePicker so the user can easily correct the date range.
            dtp_start.Focus();

            // Avoids saving the invalid term.
            return;
        }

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
            dtp_start.Focus();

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
        // Asks the user if they want to discard their changes storing the answer as a boolean
        // (true = Yes).  
        bool discard = await DisplayAlert(
            title: "Discard term changes?", 
            message: "Are you sure you want to discard any changes you made to the term?",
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