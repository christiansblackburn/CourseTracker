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

        // The start and end dates for this course.
        public DateTime StartDate { get; set; }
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

        // Determines whether or not the Objective Assessment is enabled for this course.
        public bool OAEnabled { get; set; } = false;

        // Sets the maximum length of the Objective Assessment Title column to 100 characters.
        [MaxLength(100)]
        public string OATitle { get; set; }

        // The starting and ending dates for the objective assessment.
        public DateTime OAStartDate { get; set; }
        public DateTime OAEndDate { get; set; }

        // Determines whether or not the Performance Assessment is enabled for this course.
        public bool PAEnabled { get; set; } = false;

        // Sets the maximum length of the Performanceive Assessment Title column to 100 characters.
        [MaxLength(100)]
        public string PATitle { get; set; }

        // The starting and ending dates for the objective assessment.
        public DateTime PAStartDate { get; set; }
        public DateTime PAEndDate { get; set; }


        ///<summary>This constructor is specifically for SQLite.</summary>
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
            OAEnabled = false;
            OATitle = "";
            OAStartDate = DateTime.Now;
            OAEndDate = DateTime.Now;
            PAEnabled = false;
            PATitle = "";
            PAStartDate = DateTime.Now;
            PAEndDate = DateTime.Now;

        }


        ///<summary>This constructor is for a new course.  It's not possible to create a course 
        ///object in the application without already knowing the TermID.  
        ///</summary>
        ///<param name="TermID">(int) Specifies which Term this course will be a part of.
        ///</param>
        public Course(int TermID)
        {
            ID = 0;
            this.TermID = TermID;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now;
            Title = "";
            Status = "plan to take";
            Teacher = "";
            Phone = "";
            Email = "";
            OAEnabled = false;
            OATitle = "";
            OAStartDate = DateTime.Now;
            OAEndDate = DateTime.Now;
            PAEnabled = false;  
            PATitle = "";
            PAStartDate = DateTime.Now;
            PAEndDate = DateTime.Now;

        }


        ///<summary>This constructor is specifically for creating synthetic records in
        /// DB.ConsiderDemoData().  
        ///</summary>
        ///<param name="TermID">(int) Specifies which Term this course will be a part of.
        ///</param>
        ///<param name="StartDate">(DateTime) The date the course starts.</param>
        ///<param name="EndDate">(DateTime) The date the course ends.</param>
        ///<param name="Title">(String) The course's title.</param>
        ///<param name="Status">(String) One of these values: "plan to take", "in progress", 
        ///"completed", "dropped"
        ///</param>
        ///<param name="Teacher">(String) The name of the instructor.</param>
        ///<param name="Phone">(String) The phone number of the instructor.</param>
        ///<param name="Email">(String) The email address of the instructor.</param>
        ///<param name="OAEnabled">(bool) True if this course has an objective assessment.</param>
        ///<param name="OATitle">(String) The title of the course's objective assessment.</param>
        ///<param name="OAStartDate">(DateTime) The date the objective assessment starts.</param>
        ///<param name="OAEndDate">(DateTime) The date the objective assessment ends.</param>
        ///<param name="PAEnabled">(bool) True if this course has a performance assessment.</param>
        ///<param name="PATitle">(String) The title of the course's performance assessment.</param>
        ///<param name="PAStartDate">(DateTime) The date the performance assessment starts.</param>
        ///<param name="PAEndDate">(DateTime) The date the performance assessment ends.</param>
        public Course(int TermID, DateTime StartDate, DateTime EndDate, String Title, string Status, 
                      string Teacher, string Phone, string Email, bool OAEnabled, string OATitle, 
                      DateTime OAStartDate, DateTime OAEndDate, bool PAEnabled, string PATitle, 
                      DateTime PAStartDate, DateTime PAEndDate)
        {
            // Course related properties:
            ID = 0;
            this.TermID = TermID;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.Title = Title;
            this.Status = Status;
            this.Teacher = Teacher;
            this.Phone = Phone;
            this.Email = Email;
            
            // Don't optimize this by only storing the assessment title and dates if the assessment 
            // is enabled.  That way if the user later decides to enable and had already filled 
            // things they won't have to enter any information over again.

            // Objective Assessment related properties:
            this.OAEnabled = OAEnabled;
            this.OATitle = OATitle;
            this.OAStartDate = OAStartDate;
            this.OAEndDate = OAEndDate;

            // Performance Assessment related properties:
            this.PAEnabled = PAEnabled;
            this.PATitle = PATitle;
            this.PAStartDate = PAStartDate;
            this.PAEndDate = PAEndDate;

        }
    }
}
