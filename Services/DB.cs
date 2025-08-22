using CourseTracker.Models;
using SQLite;
using System.Threading.Tasks;

namespace CourseTracker.Services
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

            // Initiates error handling.
            try
            {
                // Calculates the path to the database.
                string dbPath = Path.Combine(
                    FileSystem.AppDataDirectory, "academic_calendar.db3"
                );

                // SQLite opens and or creates the database file.
                conn = new SQLiteAsyncConnection(dbPath);

                // Opens and or creates the "terms" table (see Term.cs for definition).
                await conn.CreateTableAsync<Term>();

                // Opens and or creates the "courses" table (see Course.cs for definition).
                await conn.CreateTableAsync<Course>();

                // Opens and or creates the "notes" table (see Note.cs for definition).
                await conn.CreateTableAsync<Note>();

                // Let's the caller know the database opened successfully.
                db_open = true;

                // Causes the application to behave as though this is the first time the
                // program has ever ran.
                // await ResetFirstRun();

                // Creates demo data if it's needed.  
                await ConsiderDemoData(ExtraData: true, CollisionTest: false, FakeTerms: false);

            }

            // If there was an issue accesing or opening the database then...
            catch (Exception ex)
            {
                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to create DB connection: {ex.Message}"
                );
            }

            // Let's the caller know whether or not the database opened.
            return db_open;
        }


        /// <summary>
        /// Receives the proposed starting and ending dates and lets the caller know if they're 
        /// available.
        /// </summary>
        /// <param name="term">(Term) The proposed term to check for conflicts against.</param>
        /// <returns>True if the dates are available.</returns>
        public static async Task<bool> TermDatesAvailable(Term term)
        {
        	// Determines how many records conflict with the proposed start and end dates.
            int int_count = await conn.ExecuteScalarAsync<int>(
                "select count(*) from terms " +
                "where ID <> ? AND (" +
                    "StartDate = ? OR EndDate = ? " +
                    "OR (? < StartDate AND ? > StartDate) " +
                    "OR (? < EndDate AND ? > EndDate) " +
                    "OR (? > StartDate AND ? < EndDate));", 
                term.ID, 
                term.StartDate, term.EndDate, 
                term.StartDate, term.EndDate, 
                term.StartDate, term.EndDate, 
                term.StartDate, term.EndDate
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

            // Clears the preference record that the application was run previously
            Preferences.Clear();

            // Removes all the rows from the terms table.
            await conn.ExecuteAsync("drop table terms;");

            // Removes all the rows from the courses table.
            await conn.ExecuteAsync("drop table courses;");

            // Removes all the rows from the notes table.
            await conn.ExecuteAsync("drop table notes;");
        }


        /// <summary>
        /// Makes sure the program starts with some demo data, providing conflicting data 
        /// doesn't already exist. 
        /// </summary>
        /// <param name="ExtraData">(bool=false) Creates additional terms and courses.
        /// </param>
        /// <param name="CollisionTest">(bool=false) Tests 6 possible types of term date 
        /// collisions.</param>
        /// <param name="FakeTerms">(bool=false) Creates 15 additional terms each only 2 days long 
        /// and back to back.</param>
        /// <returns>This only returns True if the demo data was utilized.</returns>
        public static async Task<bool> ConsiderDemoData(bool ExtraData = false, 
                                                        bool CollisionTest = false, 
                                                        bool FakeTerms = false)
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

            // Creates hypothetical term for requirement C6.  
            Term t_gen = new(
                Title: "General Education", 
                StartDate: new DateTime(2025, 7, 1), 
                EndDate: new DateTime(2025, 12, 31)
            );

            // Creates a "General Education" term.
            await TermSaveIssue(t_gen);

            // Creates the required class required by C6.  
            Course c_hist = new(
                TermID: t_gen.ID,
                StartDate: new DateTime(2025, 7, 1),
                EndDate: new DateTime(2025, 7, 31),
                Title: "US History",
                Status: "plan to take",
                Teacher: "Anika Patel",
                Phone: "555-123-4567",
                Email: "anika.patel@strimeuniversity.edu",
                OAEnabled: true,
                OATitle: "12-page paper on the Civil War",
                OAStartDate: new DateTime(2025, 7, 7),
                OAEndDate: new DateTime(2025, 7, 15),
                PAEnabled: true,
                PATitle: "Final Exam",
                PAStartDate: new DateTime(2025, 7, 27),
                PAEndDate: new DateTime(2025, 7, 31)
            );

            // Saves the course to the database.
            await DB.CourseSaveIssue(c_hist);

            // If it's supposed to make additional terms and courses then...	
            if (ExtraData)
           	{

                // Creates a sample note about Mr.s Lincoln.
                Note n_linc = new(
                    CourseID: c_hist.ID,
                    Title:"Abe Lincoln's wife didn't enjoy the play.",
                    Message: "It's difficult to follow the plot while your husband is bleeding " +
                    		"out."
                );

                // Creates a sample note about MLK.
                Note n_jese = new(
                    CourseID: c_hist.ID,
                    Title: "Reverend Jesse Jackson helped assassinate MLK.",
                    Message: "It was customary to keep MLK in a room without any windows to " +
                            "avoid anyone following through on the many assassination threats.  " +
                            "However, Jesse Jackson changed MLK's hotel room to give him a " +
                            "window.  It's believed he was working for the FBI at the time.  " +
                            "Jackson has since promoted himself as a supporter of minorities " +
                            "and the poor while secretly sharing responsibility for the death " +
                            "of one of the common man's greatest advocates."
                );

                // Creates a sample note about WWII.
                Note n_wwii = new(
                    CourseID: c_hist.ID,
                    Title: "Japan was bombed to one-up Russia, not to end the war.",
                    Message: "Students have long been taught that the two bombs dropped on " +
                            "Japan were necessary to end World War II.  However, Japan and " +
                            "Germany had both already started negotiating their surrenders.  " +
                            "Japan was bombed to make sure the world, and especially Russia, " +
                            "knew the US was top dog.  Everyone learns about the ~8 million " +
                            "Jews that were needlessly exterminated.  However, ~27 million " +
                            "Russians died fighting Germany, who only lost ~5 million.  The " +
                            "other Allies fought the Axis on three fronts, while Russia fought " +
                            "on at least 5 (was it 8? check with Anika) fronts alone.  Russia " +
                            "almost single-handedly won the war, suffered an incredible loss of " +
                            "infrastructure, and paid the greatest price in loss of population." +
                            "  The US then proceeded to collect the reparations owed to Russia " +
                            "from the Axis powers, thereby initiating the Cold War."

                );

                // Saves the afforementioned notes:
                await NoteSaveIssue(n_linc);
                await NoteSaveIssue(n_jese);
                await NoteSaveIssue(n_wwii);

                // Defines a series of plausable terms.  
                Term t_web = new(
                    Title: "Web & Database",
                    StartDate: new DateTime(2026, 1, 1),
                    EndDate: new DateTime(2026, 6, 30)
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

                // If the user wants additional "fake" terms then...
                if (FakeTerms)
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

                // Creates 5 additional classes for the given term.
                Course c_pcalc1 = new(
	                TermID: t_gen.ID,
	                StartDate: new DateTime(2025, 8, 1),
	                EndDate: new DateTime(2025, 8, 31),
	                Title: "Precalculus I",
	                Status: "plan to take",
	                Teacher: "Alex Brackett",
	                Phone: "555-892-4307",
	                Email: "alex.brackett@strimeuniversity.edu",
                    OAEnabled: true,
                    OATitle: "Mid-term exam",
	                OAStartDate: new DateTime(2025, 8, 12),
	                OAEndDate: new DateTime(2025, 8, 15),
                    PAEnabled: true,
                    PATitle: "Final Exam",
	                PAStartDate: new DateTime(2025, 8, 28),
	                PAEndDate: new DateTime(2025, 8, 31)
	            );

            	Course c_spa1 = new(
	                TermID: t_gen.ID,
	                StartDate: new DateTime(2025, 9, 1),
	                EndDate: new DateTime(2025, 9, 30),
	                Title: "Spanish I",
	                Status: "plan to take",
	                Teacher: "Eduardo Montoya",
	                Phone: "555-331-8912",
	                Email: "eduardo.montoya@strimeuniversity.edu",
                    OAEnabled: true,
                    OATitle: "Mid-term exam",
	                OAStartDate: new DateTime(2025, 9, 12),
	                OAEndDate: new DateTime(2025, 9, 15),
                    PAEnabled: true,
                    PATitle: "Final Exam",
	                PAStartDate: new DateTime(2025, 9, 25),
	                PAEndDate: new DateTime(2025, 9, 30)
	            );
	            
            	Course c_spa2 = new(
	                TermID: t_gen.ID,
	                StartDate: new DateTime(2025, 10, 1),
	                EndDate: new DateTime(2025, 10, 31),
	                Title: "Spanish II",
	                Status: "plan to take",
	                Teacher: "Eduardo Montoya",
	                Phone: "555-331-8912",
	                Email: "eduardo.montoya@strimeuniversity.edu",
                    OAEnabled: true,
                    OATitle: "2-page short story",
	                OAStartDate: new DateTime(2025, 10, 15),
	                OAEndDate: new DateTime(2025, 10, 18),
                    PAEnabled: true,
                    PATitle: "Final Exam",
	                PAStartDate: new DateTime(2025, 10, 28),
	                PAEndDate: new DateTime(2025, 10, 31)
	            );

            	Course c_spa3 = new(
	                TermID: t_gen.ID,
	                StartDate: new DateTime(2025, 11, 1),
	                EndDate: new DateTime(2025, 11, 30),
	                Title: "Spanish III",
	                Status: "plan to take",
	                Teacher: "Eduardo Montoya",
	                Phone: "555-331-8912",
	                Email: "eduardo.montoya@strimeuniversity.edu",
                    OAEnabled: true,
                    OATitle: "4-page biography",
	                OAStartDate: new DateTime(2025, 11, 8),
	                OAEndDate: new DateTime(2025, 11, 13),
                    PAEnabled: true,
                    PATitle: "Final Exam",
	                PAStartDate: new DateTime(2025, 11, 28),
	                PAEndDate: new DateTime(2025, 11, 30)
	            );
	             
            	Course c_pcalc2 = new(
	                TermID: t_gen.ID,
	                StartDate: new DateTime(2025, 12, 1),
	                EndDate: new DateTime(2025, 12, 31),
	                Title: "Precalculus II",
	                Status: "plan to take",
	                Teacher: "Alex Brackett",
	                Phone: "555-892-4307",
	                Email: "alex.brackett@strimeuniversity.edu",
                    OAEnabled: true,
                    OATitle: "Mid-term exam",
	                OAStartDate: new DateTime(2025, 12, 12),
	                OAEndDate: new DateTime(2025, 12, 15),
                    PAEnabled: true,
                    PATitle: "Final Exam",
	                PAStartDate: new DateTime(2025, 12, 28),
	                PAEndDate: new DateTime(2025, 12, 31)
	            );

	            // Saves the 5 additional courses to the database.
	            await DB.CourseSaveIssue(c_pcalc1);
	            await DB.CourseSaveIssue(c_spa1);
	            await DB.CourseSaveIssue(c_spa2);
	            await DB.CourseSaveIssue(c_spa3);
	            await DB.CourseSaveIssue(c_pcalc2);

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
            }

            // Let's the caller know the demo data was utilized.
            return true;
        }

        
        /// <summary>
        /// Returns a list of Term objects from the "terms" SQLite table.  
        /// </summary>
        public static async Task<IEnumerable<Term>> TermList()
        {
            // Makes sure the database is open and the requisite tables exist.
            await Open();

            // Creates an empty list of term objects.
            List<Term> lst_term = [];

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
        	DateTime dt_max;
            
            // If there aren't any terms currently in the terms table then...
            if (await TermCount() == 0)
            {
            	// Returns today as the maximum date.  
            	dt_max = DateTime.Now;
            	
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
        /// <param name="ID">The ID of the term to return.</param>
        public static async Task<Term> TermByID(int ID)
        {
            // Initializes the return value as an empty term.  
            Term term_find = new();

            // Initiates error handling.
            try
            {
                // Populates the term object with the row data containing the correct ID.
                term_find = await conn.Table<Term>().FirstAsync(x => x.ID == ID);
			}
			
            // If something went wrong then...
            catch (Exception ex)
            {
                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to locate the requested term: {ex.Message}"
                );
            }

            // Returns either the located term record or an empty record.
            return term_find;
        }


        /// <summary>
        /// Returns either all the terms or a term with a specific ID as an IEnumerable.  
        /// </summary>
        /// <param name="ID">(int ID=0) if specified only the term with that ID is returned.</param>
        public static async Task<IEnumerable<Term>> TermGetEnum(int ID = 0)
        {
            // Declares the return type and initializes it to an empty list.
            IEnumerable<Term> term_find = [];

            // Initiates error handling.
            try
            {				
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
        /// <param name="ID">The ID of the term to delete from the "terms" table.</param>
        public static async Task TermDelete(int ID)
        {
            // Initiates error handling.
            try
            {
                // Deletes all the courses and notes associated with the input term ID.
                await CoursesDeleteFromTerm(int_term_id: ID);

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
        /// Saves the term object in the "terms" table and returns a string with any issues 
        /// encountered.
        /// </summary>
        /// <param name="term">The term object to save in the "terms" table.</param>
        /// <returns>An empty string if successfull, otherwise the reason for the failure.</returns>
        public static async Task<string> TermSaveIssue(Term term)
        {
            // Stores error messages that are displayed and logged.  
            string str_issue = "";

            // Initiates error handling.
            try
            {
                // If a conflicting record exists in the Terms table then...
                if (await TermDatesAvailable(term) == false)
                {
                    // Describes the reason saving isn't possible (:d below makes sure only the
                    // date is displayed from the DateTime property).   
                    str_issue = "The term you're trying to save conflicts with one or more " +
                        $"pre-existing terms.  Please adjust your start ({term.StartDate:d}) " +
                        $"or end dates ({term.EndDate:d}) and try again.";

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
        	// Calculates and stores the number of term rows in the table.  
            int int_terms = await conn.ExecuteScalarAsync<int>("Select count(*) from terms;");

			// Returns the number of rows/records to the caller.
            return int_terms;
        }
        
        
        ///<summary>Returns the total number of courses already assigned to the input term.  This 
        /// is needed so the GUI can prevent the user from adding more than 6 courses in a given 
        /// term.  It's also helpful if the user clicks the [Delete] button and there aren't any 
        /// courses for them to select.  This information prevents the program from still telling 
        /// them to select something.
        ///</summary>
        ///<param name="int_term_id">Courses associated with this term ID are counted.</param>
        public static async Task<int> CoursesInTermCount(int int_term_id)
        {
            // Calculates and stores the number of course rows in the table.  
            int int_courses = await conn.ExecuteScalarAsync<int>(
            	"Select count(*) " +
            	"from courses " +
            	"where TermID = ?;",
            	int_term_id
            );

            // Returns the number of courses in the current term to the caller.
            return int_courses;
        }


        /// <summary>
        /// Returns all courses from the selected term sorted by the start date and title in a 
        /// list.
        /// </summary>
        /// <param name="int_term_id">(int) The ID of the term all the desired courses should belong to.
        /// </param>
        /// <returns>Returns an IEnumerable of courses objects.</returns>
        public static async Task<IEnumerable<Course>> CoursesInTerm(int int_term_id)
        {
            // Stores all the courses in the table.
            List<Course> lst_courses;

            // Stores courses from the selected term sorted by the start date and title in a list.
            lst_courses = await conn.Table<Course>().Where(x => x.TermID == int_term_id)
                                                .OrderBy(x => x.StartDate)
                                                .ThenBy(x => x.Title)
                                                .ToListAsync();

            // Returns the list of courses to the caller.
            return lst_courses;
        }


        /// <summary>
        /// Deletes the course with the requested ID.  
        /// </summary>
        /// <param name="ID">The ID of the course to delete from the "courses" table.</param>
        public static async Task CourseDelete(int ID)
        {
            // Initiates error handling.
            try
            {
                // Deletes all the notes associated with the input course ID.
                await NotesDeleteFromCourse(int_course_id: ID);

                // Deletes the requested course
                await conn.DeleteAsync<Course>(ID);
            }

            // If something went wrong then...
            catch (Exception ex)
            {
                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to delete the requested course: {ex.Message}"
                );
            }
        }


        /// <summary>Deletes all the courses associated with the input term ID.  In addition, all 
        /// the notes associated with each course are also deleted.
        /// </summary>
        /// <param name="int_term_id">Courses associated with this term ID deleted.</param>
        public static async Task CoursesDeleteFromTerm(int int_term_id)
        {
            // Loops through each courses in the term and...
            foreach (Course course in await CoursesInTerm(int_term_id))
            {
                // Deletes all the notes associated with the course.
                await NotesDeleteFromCourse(int_course_id: course.ID);

            }

            // Deletes all the courses associated with the input term ID.
            await conn.ExecuteAsync(
                "delete " +
                "from courses " +
                "where TermID = ?;",
                int_term_id
            );

        }


        /// <summary>
        /// Saves the course object in the "courses" table and returns a string with any issues 
        /// encountered.
        /// </summary>
        /// <param name="course">The course object to save in the "courses" table.</param>
        /// <returns>An empty string if successfull, otherwise the reason for the failure.</returns>
        public static async Task<string> CourseSaveIssue(Course course)
        {
            // Stores error messages that are displayed and logged.  
            string str_issue = "";

            // Initiates error handling.
            try
            {
                // If this is a new record then...
                if (course.ID == 0)
                {
                    // Adds the record to the table.
                    await conn.InsertAsync(course);
                }

                // If this is an old record then...
                else
                {
                    // Modifies the record in the table.
                    await conn.UpdateAsync(course);
                }
            }

            // If something went wrong then...
            catch (Exception ex)
            {
                // Generates the error message that is both logged and returned to the caller.
                str_issue = $"Failed to save the requested Course: {ex.Message}";

                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(str_issue);
            }

            // Let's the caller know whether or not the course was saved.
            return str_issue;
        }


        /// <summary>
        /// Returns the Course object from the "courses" SQLite table with the requested ID.
        /// </summary>
        /// <param name="ID">The ID of the course to return.</param>
        public static async Task<Course> CourseByID(int ID)
        {
            // Initializes the return value as an empty course.  
            Course course_find = new();

            // Initiates error handling.
            try
            {
                // Populates the course object with the row data containing the correct ID.
                course_find = await conn.Table<Course>().FirstAsync(x => x.ID == ID);
            }

            // If something went wrong then...
            catch (Exception ex)
            {
                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to locate the requested course: {ex.Message}"
                );
            }

            // Returns either the located course record or an empty record.
            return course_find;
        }


        /// <summary>
        /// Returns the ID of the last inserted row in whatever table was last modified. 
        /// </summary>
        public static async Task<int> LastInsertID()
        {
            // Stores the ID of the last inserted row in whatever table was last modified. 
            int int_last_id = await conn.ExecuteScalarAsync<int>("Select last_insert_rowid();");

            // Returns the ID of the last inserted row to the caller.
            return int_last_id;
        }


        /// <summary>
        /// Returns all notes for the selected course sorted by the start date and title in a 
        /// list.
        /// </summary>
        /// <param name="int_course_id">(int) The ID of the course all the notes should belong to.
        /// </param>
        /// <returns>Returns an IEnumerable of notes objects.</returns>
        public static async Task<IEnumerable<Note>> NotesInCourse(int int_course_id)
        {
            // Stores all the notes in the table.
            List<Note> lst_notes;

            // Stores notes from the selected note sorted by the start date and title in a list.
            lst_notes = await conn.Table<Note>().Where(x => x.CourseID == int_course_id)
                                                .OrderBy(x => x.DateModified)
                                                .ThenBy(x => x.Title)
                                                .ToListAsync();

            // Returns the list of notes to the caller.
            return lst_notes;
        }


        /// <summary>Returns the total number of notes already assigned to the input course.  This 
        /// is helpful if the user clicks the [Share], [Edit] or [Delete] buttons and there aren't 
        /// any notes for them to select.  This information prevents the program from still telling 
        /// them to select something.
        /// </summary>
        /// <param name="int_course_id">Notes associated with this course ID are counted.</param>
        public static async Task<int> NotesInCourseCount(int int_course_id)
        {
            // Calculates and stores the number of note rows in the table.  
            int int_notes = await conn.ExecuteScalarAsync<int>(
                "Select count(*) " +
                "from notes " +
                "where CourseID = ?;",
                int_course_id
            );

            // Returns the number of notes in the current course to the caller.
            return int_notes;
        }


        /// <summary>Deletes all the notes associated with the input course ID.</summary>
        /// <param name="int_course_id">Notes associated with this course ID are deleted.</param>
        public static async Task NotesDeleteFromCourse(int int_course_id)
        {
            // Deletes all the Notes for a given course ID.
            await conn.ExecuteAsync(
                "delete " +
                "from notes " +
                "where CourseID = ?;",
                int_course_id
            );

        }


        /// <summary>
        /// Deletes the note with the requested ID.  
        /// </summary>
        /// <param name="ID">The ID of the note to delete from the "notes" table.</param>
        public static async Task NoteDelete(int ID)
        {
            // Initiates error handling.
            try
            {
                // Deletes the requested note
                await conn.DeleteAsync<Note>(ID);
            }

            // If something went wrong then...
            catch (Exception ex)
            {
                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to delete the requested note: {ex.Message}"
                );
            }
        }


        /// <summary>
        /// Saves the note object in the "notes" table and returns a string with any issues 
        /// encountered.
        /// </summary>
        /// <param name="note">The note object to save in the "notes" table.</param>
        /// <returns>An empty string if successfull, otherwise the reason for the failure.</returns>
        public static async Task<string> NoteSaveIssue(Note note)
        {
            // Stores error messages that are displayed and logged.  
            string str_issue = "";

            // Initiates error handling.
            try
            {
                // Revises the date modified to the current date and time.
                note.DateModified = DateTime.Now;

                // If this is a new record then...
                if (note.ID == 0)
                {
                    // Adds the record to the table.
                    await conn.InsertAsync(note);
                }

                // If this is an old record then...
                else
                {
                    // Modifies the record in the table.
                    await conn.UpdateAsync(note);
                }
            }

            // If something went wrong then...
            catch (Exception ex)
            {
                // Generates the error message that is both logged and returned to the caller.
                str_issue = $"Failed to save the requested note: {ex.Message}";

                // Describes the issue in the debug console.  
                System.Diagnostics.Debug.WriteLine(str_issue);
            }

            // Let's the caller know whether or not the note was saved.
            return str_issue;
        }
    }
}
