using SQLite;


namespace CourseTracker.Models
{

    /// <summary>
    /// This defines both the Note class and all the columns it'll occupy in the SQLite notes
    /// table.
    /// </summary>  
    [Table("notes")]
    public class Note
    {
        // Identifies the primary key for this table.  
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        // Identifies the course associated with this note.
        public int CourseID { get; set; }

        // When the note was last saved.  
        public DateTime DateModified { get; set; }

        // Sets the maximum length of the Title column to 100 characters.
        [MaxLength(100)]
        public string Title { get; set; }

        // Sets the maximum length of the Message column to 100 characters.
        [MaxLength(8192)]
        public string Message { get; set; }

        // This defines a Note record for use by SQLite when creating the notes table. 
        public Note()
        {
            ID = 0;
            CourseID = 0;
            Title = "";
            Message = "";
            DateModified = DateTime.Now;
        }

        /// <summary>
        /// This defines a new note that would get populated on the NoteEdit page.
        /// </summary>
        /// <param name="CourseID">(int) The ID of the course this note is about.</param>
        public Note(int CourseID)
        {
            ID = 0;
            this.CourseID = CourseID;
            Title = "";
            Message = "";
            DateModified = DateTime.Now;    
        }

        /// <summary>
        /// This constructor is for synthetic note creation. 
        /// </summary>
        /// <param name="CourseID">(int) The ID of the course this note is about.</param>
        /// <param name="Title">(string) The note's title.</param>
        /// <param name="Message">(string) The note's main message.</param>
        public Note(int CourseID, String Title, string Message)
        {
            ID = 0;
            this.CourseID = CourseID;
            this.Title = Title;
            this.Message = Message;
            DateModified = DateTime.Now;

        }


        /// <summary>
        /// This contstructor is used to create a deep copy of a given note.  This helps the Note 
        /// Edit page know whether or not there are unsaved changes when the user clicks the 
        /// [Cancel] button.
        /// </summary>
        /// <param name="ID">(int) The ID of the note.</param>
        /// <param name="CourseID">(int) The ID of the course this note is about.</param>
        /// <param name="Title">(string) The note's title.</param>
        /// <param name="Message">(string) The note's main message.</param>
        public Note(int ID, int CourseID, String Title, string Message, DateTime DateModified)
        {
            this.ID = ID;
            this.CourseID = CourseID;
            this.Title = Title;
            this.Message = Message;
            this.DateModified = DateModified;

        }


        /// <summary>
        /// This function only returns true if the two Note objects are an exact match.
        /// </summary>
        /// <param name="other">(Note) The note to compare to this one.</param>
        public bool Equals(Note other)
        {
            // Stores whether or not the two notes are equal.  
            bool bol_equal = false;

            // Records whether or not the two notes are equal.  The first check makes sure the
            // other object isn't null, because it could be and trying to read properties from 
            // nothing is going to crash. 
            bol_equal = other != null
                && other.ID == ID
                && other.DateModified == DateModified 
                && other.Title == Title 
                && other.Message == Message;

            // Let's the caller know whether or not the two notes are equal.
            return bol_equal;
        }

    }
}
