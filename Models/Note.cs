using SQLite;


namespace TermPlanner.Models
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

        // The DateModified column is unique, because a term can either start or end on that day.
        public DateTime DateModified { get; set; }

        // Sets the maximum length of the Title column to 100 characters.
        [MaxLength(100), Unique]
        public string Title { get; set; }

        // Sets the maximum length of the Message column to 100 characters.
        [MaxLength(8192), Unique]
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

        // This defines a new note that would get populated on the NoteEdit page.
        public Note(int CourseID)
        {
            ID = 0;
            this.CourseID = CourseID;
            Title = "";
            Message = "";
            DateModified = DateTime.Now;    
        }

        // This is for synthetic note creation for testing purposes.  
        public Note(int CourseID, String Title, string Message)
        {
            ID = 0;
            this.CourseID = CourseID;
            this.Title = Title;
            this.Message = Message;
            DateModified = DateTime.Now;

        }
    }
}
