using SQLite;

namespace TermPlanner.Models
{

    /// <summary>
    /// This defines both the Course class and all the columns it'll occupy in the SQLite courses 
    /// table.
    /// </summary>  
    [Table("courses")]
    public class Course
    {
        // Identifies the primary key for this table.  
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        
        // Stores the term that this class belongs to.  
        public int TermID { get; set; }

        // The StartDate column is unique, because a term can either start or end on that day.
        public DateTime StartDate { get; set; }

        // The EndDate column is unique, because a term can either start or end on that day.
        public DateTime EndDate { get; set; }

        // Sets the maximum length of the Title column to 100 characters.
        [MaxLength(100)]
        public string Title { get; set; }

        // Sets the maximum length for the status column.  It will wind up containing one of these values:
        // (in progress, completed, dropped, plan to take).  
        [MaxLength(12)]
        public string Status { get; set; }

        // Sets the maximum length of the Teacher column to 100 characters.
        [MaxLength(100)]
        public string Teacher { get; set; }

        // Sets the maximum length of the phone column to 12 characters.
        [MaxLength(12)]
        public string Phone { get; set; }

        // Sets the maximum length of the email column to 200 characters.
        [MaxLength(200)]
        public string Email { get; set; }

        // Sets the maximum length of the Objective Assessment Title column to 100 characters.
        [MaxLength(100)]
        public string OATitle { get; set; }

        // The Objective Assessment StartDate column is unique, because a term can either start or
        // end on that day.
        [Unique]
        public DateTime OAStartDate { get; set; }

        // The Objective Assessment EndDate column is unique, because a term can either start or
        // end on that day.
        [Unique]
        public DateTime OAEndDate { get; set; }

        // Sets the maximum length of the Performanceive Assessment Title column to 100 characters.
        [MaxLength(100)]
        public string PATitle { get; set; }

        // The Performanceive Assessment StartDate column is unique, because a term can either start or
        // end on that day.
        [Unique]
        public DateTime PAStartDate { get; set; }

        // The Performanceive Assessment EndDate column is unique, because a term can either start or
        // end on that day.
        [Unique]
        public DateTime PAEndDate { get; set; }


        public Course()
        {
            ID = 0;
            TermID = 0;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now;
            Title = "";
            Status = "plan to take";
            Teacher = "";
            Phone = "";
            Email = "";
            OATitle = "";
            OAStartDate = DateTime.Now;
            OAEndDate = DateTime.Now;
            PATitle = "";
            PAStartDate = DateTime.Now;
            PAEndDate = DateTime.Now;

        }


        public Course(int TermID, DateTime StartDate, DateTime EndDate, String Title, string Status, 
                      string Teacher, string Phone, string Email, string OATitle, 
                      DateTime OAStartDate, DateTime OAEndDate, string PATitle, 
                      DateTime PAStartDate, DateTime PAEndDate)
        {
            ID = 0;
            this.TermID = TermID;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.Title = Title;
            this.Status = Status;
            this.Teacher = Teacher;
            this.Phone = Phone;
            this.Email = Email;
            this.OATitle = OATitle;
            this.OAStartDate = OAStartDate;
            this.OAEndDate = OAEndDate;
            this.PATitle = PATitle;
            this.PAStartDate = PAStartDate;
            this.PAEndDate = PAEndDate;

        }
    }
}
