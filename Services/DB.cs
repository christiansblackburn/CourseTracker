using TermPlanner.Models;
using SQLite;
using System.Threading.Tasks;

namespace TermPlanner.Services
{

    internal class DB
    {
        public static SQLiteAsyncConnection? conn { get; set; }

        // Stores whether or not the database is open.  
        private static bool db_open = false;

        /// <summary>
        /// Makes sure the database is open and the requisite tables exists.
        /// </summary>
        /// <returns>This only returns true if a connection was successfully established and all
        /// the requisite tables were created with out issue.</returns>
        public static async Task<bool> Open()
        {

            // If the database isn't already open then...
            if (db_open == false)
            {
                // Initiates error handling.
                try
                {
                    // Calculates the path to the database.
                    string dbPath = Path.Combine(
                        FileSystem.AppDataDirectory, "academic_calendar.db3"
                    );

                    // SQLite opens and or creates the database file.
                    conn = new SQLiteAsyncConnection(dbPath);

                    // Opens and or creates the Terms table (see Term.cs for definition).
                    await conn.CreateTableAsync<Term>();

                    // Let's the caller know the database opened successfully.
                    db_open = true;

                    // Causes the application to behave as though this is the first time the
                    // program has ever ran.
                    // await ResetFirstRun();

                    // Creates demo data if it's needed.  
                    await ConsiderDemoData(ExtraTerms: false, CollisionTest: false);

                }

                // If there was an issue accesing or opening the database then...
                catch (Exception ex)
                {
                    // Describes the issue in the debug console.  
                    System.Diagnostics.Debug.WriteLine(
                        $"Failed to create DB connection: {ex.Message}"
                    );
                }
            }

            // Let's the caller know whether or not the database opened.
            return db_open;
        }


        /// <summary>
        /// Receives the proposed starting and ending dates and lets the caller know if they're 
        /// available.
        /// </summary>
        /// <param name="dt_start">The start date.</param>
        /// <param name="dt_end">The end date.</param>
        /// <param name="ID">(int=0) The ID of the term being modified.</param>
        /// <returns>True if the dates are available.</returns>
        public static async Task<bool> TermDatesAvailable(DateTime dt_start, DateTime dt_end, int ID=0)
        {
        	// Determines how many records conflict with the proposed start and end dates.
            int int_count = await conn.ExecuteScalarAsync<int>(
                "select count(*) from terms " +
                "where ID <> ? AND (" +
                    "StartDate = ? OR EndDate = ? " +
                    "OR (? < StartDate AND ? > StartDate) " +
                    "OR (? < EndDate AND ? > EndDate) " +
                    "OR (? > StartDate AND ? < EndDate));", 
                ID, dt_start, dt_end, dt_start, dt_end, dt_start, dt_end, dt_start, dt_end
            );
           
            // Only reports that the dates are available if there are no conflicting timeframes.
            return int_count == 0;
        }


        /// <summary>
        /// Removes the pre-existing history so the application will think this is the first 
        /// time it's running. Any rows in the database's tables and preferences are cleared.  
        /// </summary>
        public static async Task ResetFirstRun()
        {
            // Makes sure the database is open and the requisite tables exist.
            await Open();

            // Clears the preference record that the application was run previously
            Preferences.Clear();

            // Removes all the rows from the Terms table.
            await conn.ExecuteAsync("delete from terms;");
        }


        /// <summary>
        /// Makes sure the program starts with some demo data, providing conflicting data 
        /// doesn't already exist. 
        /// </summary>
        /// <param name="ExtraTerms">(bool=false) Creates 15 fake terms that are only 2 days long.
        /// </param>
        /// <param name="CollisionTest">(bool=false) Tests 6 possible types of term date 
        /// collisions.</param>
        /// <returns>This only returns True if the demo data was utilized.</returns>
        public static async Task<bool> ConsiderDemoData(bool ExtraTerms = false, bool CollisionTest = false)
        {
            // Used to make extra terms if needed.
            Term t_fake;

            // Used to store the number of each fake 2 day term. 
            int int_fake;

            // If this is the first time running the program then...
            if (Preferences.Get("first_run", true))
            {
                // Record that the program has been run previously for next time.
                Preferences.Set("first_run", false);
            }
            // If this isn't the first time running the program then...
            else
            {
                // Avoids recreating data that the user might have deliberately deleted.  Let's the
                // caller know the demo data wasn't utilized.  
                return false;
            }

            // This is called from inside of Open() so there's no need to re-open.
            // await Open();   

            // Creates hypothetical term objects:
            Term t_gen = new(
                Title: "General Education", 
                StartDate: new DateTime(2025, 7, 1), 
                EndDate: new DateTime(2025, 12, 31)
            );

            Term t_web = new(
                Title: "Web & Database", 
                StartDate: new DateTime(2026, 1, 1), 
                EndDate: new DateTime(2026, 6, 30 )
            );
            
            Term t_cs = new(
                Title: "C#", 
                StartDate: new DateTime(2026, 7, 1), 
                EndDate: new DateTime(2026, 12, 31)
            );

            Term t_mob = new(
                Title: "Mobile Apps",
                StartDate: new DateTime(2027, 1, 1),
                EndDate: new DateTime(2027, 6, 30)
            );

            Term t_cs2 = new(
                Title: "C# 2",
                StartDate: new DateTime(2027, 7, 1),
                EndDate: new DateTime(2027, 12, 31)
            );

            Term t_cap = new(
                Title: "Capstone",
                StartDate: new DateTime(2028, 1, 1),
                EndDate: new DateTime(2028, 6, 30)
            );

            // Creates a "General Education" term.
            await TermSaveIssue(t_gen);
 
            // Creates a "Web & Database" term.
            await TermSaveIssue(t_web);

            // Creates a "C#" term.
            await TermSaveIssue(t_cs);

            // Creates a "C# 2" term.
            await TermSaveIssue(t_cs2);

            // Creates a "Mobile Apps" term.
            await TermSaveIssue(t_mob);

            // Creates a "Capstone" term.
            await TermSaveIssue(t_cap);

            /**********************************************************************************************/
            // Collision tests for terms
            /**********************************************************************************************/

            // If it's supposed to test for colliding term dates.
            if (CollisionTest)
            {
                // Creates a term with a start and end date inside of another term.
                Term t_collide1 = new(
                    Title: "Collide 1",
                    StartDate: new DateTime(2028, 2, 3),
                    EndDate: new DateTime(2028, 5, 20)
                );

                // Creates a term with the same start date as another term.
                Term t_collide2 = new(
                    Title: "Collide 2",
                    StartDate: new DateTime(2028, 1, 1),
                    EndDate: new DateTime(2028, 5, 20)
                );

                // Creates a term with the same end date as another term.
                Term t_collide3 = new(
                    Title: "Collide 3",
                    StartDate: new DateTime(2028, 2, 3),
                    EndDate: new DateTime(2028, 6, 30)
                );

                // Creates a term that starts before and ends within another term.
                Term t_collide4 = new(
                    Title: "Collide 4",
                    StartDate: new DateTime(2027, 12, 30),
                    EndDate: new DateTime(2028, 5, 20)
                );

                // Creates a term that starts during and ends after another term.
                Term t_collide5 = new(
                    Title: "Collide 5",
                    StartDate: new DateTime(2028, 3, 30),
                    EndDate: new DateTime(2028, 7, 20)
                );

                // Creates a term that starts before and ends after another term.
                Term t_collide6 = new(
                    Title: "Collide 6",
                    StartDate: new DateTime(2027, 9, 30),
                    EndDate: new DateTime(2028, 9, 30)
                );

                // Tries to save each of these terms and each should fail:
                await TermSaveIssue(t_collide1);
                await TermSaveIssue(t_collide2);
                await TermSaveIssue(t_collide3);
                await TermSaveIssue(t_collide4);
                await TermSaveIssue(t_collide5);
                await TermSaveIssue(t_collide6);
            }

            // If it's supposed to make another 15 terms then...	
            if (ExtraTerms)
           	{
           		// Loops through every other day in the month from 2 to 30.  
	            for (int int_day = 2; int_day < 31; int_day +=2)
	            {
                    // Converts int_day back to a number from 1-15.  
                    int_fake = int_day / 2;

                    // Creates a Term object with the title "Fake Term n" (where n is the count).  
                    t_fake = new(
                        Title: $"Fake Term {int_fake}",
                        StartDate: new DateTime(2028, 7, int_day - 1),
                        EndDate: new DateTime(2028, 7, int_day)
                    );

                    // Saves the fake term.
                    await TermSaveIssue(t_fake);
            	}
        	}

            // Let's the caller know the demo data was utilized.
            return true;
        }
        
        /// <summary>
        /// Returns a list of Term objects from the "terms" SQLite table.  
        /// </summary>
        public static async Task<IEnumerable<Term>> TermFullList()
        {
            // Makes sure the database is open and the requisite tables exist.
            await Open();

            // Creates a List of term objects.
            List<Term> lst_term;

            // Reads out the entire table sorted by date and stores it in a list.
            lst_term = await conn.Table<Term>().OrderBy(t => t.StartDate).ToListAsync();

			// Returns the list of terms to the caller.
            return lst_term;
        }


        /// <summary>
        /// Returns the date that's the furthest in the future in the terms table.  If the terms 
        /// table is empty it returns today's date. 
        /// </summary>
        public static async Task<DateTime> TermMaxDate()
        {
        	// Stores the date furthest in the future in the terms table.  
        	DateTime? dt_max;

            // Makes sure the database is open and the requisite tables exist.
            await Open();
            
            // If there aren't any terms currently in the terms table then...
            if (await TermCount() == 0)
            {
            	// Returns today as the maximum date.  
            	dt_max = DateTime.Now();
            	
        	}
        	
        	// If there are terms in the terms table then...
        	else
        	{
        		// Stores the maximum date in the terms table.  
            	dt_max = await conn.ExecuteScalarAsync<DateTime>("Select max(EndDate) from terms;");
        	}
	
            // Returns the date further into the future to the caller.  
            return dt_max;
        }


        /// <summary>
        /// Returns the Term object from the "terms" SQLite table with the requested ID.  
        /// </summary>
        public static async Task<Term> TermByID(int ID)
        {
            // Initializes the return value as an empty term.  
            Term term_find = new();

            // Initiates error handling.
            try
            {
                // Makes sure the database is open and the requisite tables exist.
                await Open();

                // Populates the term object with the row data containing the correct ID.
                term_find = await conn.Table<Term>().FirstAsync(x => x.ID == ID);
			}
			
            // If something went wrong then...
            catch (Exception ex)
            {
                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to locate the requested Term: {ex.Message}"
                );
            }

            // Returns either the located term record or an empty record.
            return term_find;
        }


        /// <summary>
        /// Returns either all the terms or a a term with a specific ID as an IEnumerable.  
        /// </summary>
        /// <param name="ID">(int ID=0) if specified only the term with that ID is returned.</param>
        public static async Task<IEnumerable<Term>> TermGetEnum(int ID = 0)
        {
            // Declares the return type and initializes it to an empty list.
            IEnumerable<Term> term_find = Enumerable.Empty<Term>();

            // Initiates error handling.
            try
            {
                // Makes sure the database is open and the requisite tables exist.
                await Open();
				
				// If a specific record needs to be returned then...
				if (ID != 0)
				{
	                // Populates the term object with the row data containing the correct ID.
	                term_find = await conn.Table<Term>().Where(x => x.ID == ID).ToListAsync();
	            }
	            
	            // If all the records should be returned then...
	            else
	            {
	            	// Populates the term object with the row data containing the correct ID.
	                term_find = await conn.Table<Term>().ToListAsync();
	           	}   
            }

            // If something went wrong then...
            catch (Exception ex)
            {
                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to locate the requested Term: {ex.Message}"
                );
            }

            // Returns the either the located term record or an empty record.
            return term_find;
        }


        /// <summary>
        /// Deletes the term with the requested ID.  
        /// </summary>
        /// <param name="ID">The ID of the term to delete from the "Terms" table.</param>
        public static async Task TermDelete(int ID)
        {
            // Initiates error handling.
            try
            {
                // Makes sure the database is open and the requisite tables exist.
                await Open();

                // Deletes the requested term
                await conn.DeleteAsync<Term>(ID);
            }

            // If something went wrong then...
            catch (Exception ex)
            {
                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to delete the requested Term: {ex.Message}"
                );
            }
        }


        /// <summary>
        /// Saves the term object in the "Terms" table and returns a string with any issues 
        /// encountered.
        /// </summary>
        /// <param name="term">The term object to save in the "Terms" table.</param>
        /// <returns>An empty string if successfull, otherwise the reason for the failure.</returns>
        public static async Task<string> TermSaveIssue(Term term)
        {
            // Stores error messages that are displayed and logged.  
            string str_issue = "";

            // Initiates error handling.
            try
            {
                // Makes sure the database is open and the requisite tables exist.
                await Open();

                // If a conflicting record exists in the Terms table then...
                if (await TermDatesAvailable(term.StartDate, term.EndDate) == false)
                {
                    // Describes the reason saving isn't possible (:d below makes sure only the
                    // date is displayed from the DateTime property).   
                    str_issue = "The term you're trying to save conflicts with one or more " +
                        $"pre-existing terms.  Please adjust your start ({term.StartDate:d}) " +
                        $" or end dates ({term.EndDate:d}) and try again.";

                    // Passes the issue down the exception handler below.  
                    throw new Exception(str_issue);
                }

                // If this is a new record then...
                if (term.ID == 0)
                {
                    // Adds the record to the table.
                    await conn.InsertAsync(term);
                }

                // If this is an old record then...
                else
                {
                    // Modifies the record in the table.
                    await conn.UpdateAsync(term);
                }
            }

            // If something went wrong then...
            catch (Exception ex)
            {
                // Generates the error message that is both logged and returned to the caller.
                str_issue = $"Failed to save the requested Term: {ex.Message}";

                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(str_issue);
            }

			// Let's the caller know whether or not the term was saved.
            return str_issue;
        }
        
            
		///<summary>Returns the total number of term records in the terms table.</summary>
        public static async Task<int> TermCount()
        {
			// Makes sure the database is open and the requisite tables exist.
			await Open();
        	
        	// Calculates and stores the number of term rows in the table.  
            int int_terms = await conn.ExecuteScalarAsync<int>("Select count(*) from terms;");

			// Returns the number of rows/records to the caller.
            return int_terms;
        }
    }
}
