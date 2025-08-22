using SQLite;


namespace CourseTracker.Models
{

    /// <summary>
    /// This defines both the Term class and all the columns it'll occupy in the SQLite terms 
    /// table.
    /// </summary>  
    [Table("terms")]
    public class Term
    {
        // Identifies the primary key for this table.  
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        // The StartDate column is unique, because a term can either start or end on that day.
        [Unique]
        public DateTime StartDate { get; set; }

        // The EndDate column is unique, because a term can either start or end on that day.
        [Unique]
        public DateTime EndDate { get; set; }

        // Sets the maximum length of the Title column to 100 characters.
        [MaxLength(100), Unique]
        public string Title { get; set; }


        /// <summary>
        /// This constructor creates an empty term with default values.
        /// </summary>
        public Term()
        {
            ID = 0;
            StartDate = DateTime.Today;
            EndDate = DateTime.Today;
            Title = "";

        }


		/// <summary>
        /// This constructor is used to create synthetic terms in DB.ConsiderDemoData().
        /// </summary>
        /// <param name="StartDate">(DateTime) The date the term starts.</param>
        /// <param name="EndDate">(DateTime) The date the term ends.</param>
        /// <param name="Title">The term's title.</param>
        public Term(String Title, DateTime StartDate, DateTime EndDate)
        {
            ID = 0;
			this.Title = Title;
            this.StartDate = StartDate;
            this.EndDate = EndDate;

        }
        
        /// <summary>
        /// This constructor is used to create a deep copy of a term. This helps the [Cancel] 
        /// button on the Edit Term page to know whether or not there are unsaved changes. 
        /// </summary>
        /// <param name="ID">(int) The term's ID.</param>
        /// <param name="StartDate">(DateTime) The date the term starts.</param>
        /// <param name="EndDate">(DateTime) The date the term ends.</param>
        /// <param name="Title">The term's title.</param>
        public Term(int ID, String Title, DateTime StartDate, DateTime EndDate)
        {
            this.ID = ID;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.Title = Title;

        }


        /// <summary>
        /// Returns true if the current term is equal to another term, false otherwise.  This helps 
        /// the [Cancel] button on the Edit Term page to know whether or not there are unsaved 
        /// changes.
        /// </summary>
        public bool Equals(Term other)
        {
        	// Stores whether the terms are equal.  
            bool bol_equal = false;

			// If the other terms is null or any of its properties don't match false is stored, 
			// otherwise it stores True.
            bol_equal =  other != null & ID == other.ID &&
                   StartDate == other.StartDate &&
                   EndDate == other.EndDate &&
                   Title == other.Title;
			
			// Let's the caller know whether or not the two terms match.	
            return bol_equal;
        }
    }
}
