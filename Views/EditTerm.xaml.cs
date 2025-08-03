using System.Runtime.CompilerServices;
using TermPlanner.Models;
using TermPlanner.Services;

namespace TermPlanner.Views;

public partial class EditTerm : ContentPage
{
	// Stores the term the page is interacting with.
	private Term? trm_page;
	
	public EditTerm()
	{
		InitializeComponent();
	}

    private async void btn_save_clicked(object sender, EventArgs e)
    {
    	// If the user is adding a new term then...
    	if (trm_page == null)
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
	        Title = ent_title.Text;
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

        // Saves the term data.  
        await DB.TermSaveIssue(trm_page);

        // Determines how many term records exist.  
        int int_count = await DB.TermCount();

        // Let's the user know how many terms exist in the database (this value should have just
        // incremented).
        await DisplayAlert(
            title: "Terms",
            message: $"New Term Count: {int_count}",
            cancel: "OK"
        );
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
            // Returns back to the previous page.
            // I don't believe Navigation.* is supported by .NET 9.0.
            // await Navigation.PopAsync();
        }
    }
}