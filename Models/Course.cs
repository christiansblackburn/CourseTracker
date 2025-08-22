using SQLite;

namespace CourseTracker.Models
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


        ///<summary>
        /// This constructor is specifically for creating a deep copy of a course object.  This 
        /// helps the Edit Course page determine whether or not to prompt the user about unsaved 
        /// changes before leaving the page.
        ///</summary>
        ///<param name="ID">(int) The ID of the course.</param>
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
        public Course(int ID, int TermID, DateTime StartDate, DateTime EndDate, String Title, string Status,
                      string Teacher, string Phone, string Email, bool OAEnabled, string OATitle,
                      DateTime OAStartDate, DateTime OAEndDate, bool PAEnabled, string PATitle,
                      DateTime PAStartDate, DateTime PAEndDate)
        {
            // Course related properties:
            this.ID = ID;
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


        /// <summary>
        /// Returns a string representation of the course object. 
        /// </summary>
        public override string ToString()
        {
            // Generates a string representation of the course object.
            string str_course =  "Course:\n" +
                                $"\tID: {ID}\n " +
                                $"\tTermID: {TermID}\n " +
                                $"\tStartDate: {StartDate.ToShortDateString()}\n " +
                                $"\tEndDate: {EndDate.ToShortDateString()}\n " +
                                $"\tTitle: {Title}\n " +
                                $"\tStatus: {Status}\n " +
                                $"\tTeacher: {Teacher}\n " +
                                $"\tPhone: {Phone}\n " +
                                $"\tEmail: {Email}\n " +
                                $"\tOAEnabled: {OAEnabled}\n " +
                                $"\tOATitle: {OATitle}\n " +
                                $"\tOAStartDate: {OAStartDate.ToShortDateString()}\n " +
                                $"\tOAEndDate: {OAEndDate.ToShortDateString()}\n " +
                                $"\tPAEnabled: {PAEnabled}\n " +
                                $"\tPATitle: {PATitle}\n " +
                                $"\tPAStartDate: {PAStartDate.ToShortDateString()}\n " +
                                $"\tPAEndDate: {PAEndDate.ToShortDateString()}";

            // Returns the string representation to the caller.
            return str_course;
        }


        /// <summary> 
        /// Returns whether or not this course is equal to another course object.  This helps the 
        /// Edit Course page determine whether or not to prompt the user about unsaved changes 
        /// before leaving the page.
        /// </summary>
        /// <param name="other">The course to compare this course with.</param>
        public bool Equals(Course other)
        {
            // Determines whether or not two course objects are equal.  
            bool bol_equal = false;

            // Returns true only if all the properties are equal between this course and the
            // other.  The first check is to make sure the other course isn't in fact null.  
            bol_equal = other != null 
                && ID == other.ID 
                && TermID == other.TermID 
                && StartDate == other.StartDate 
                && EndDate == other.EndDate 
                && Title == other.Title 
                && Status == other.Status 
                && Teacher == other.Teacher 
                && Phone == other.Phone 
                && Email == other.Email 
                && OAEnabled == other.OAEnabled 
                && OATitle == other.OATitle 
                && OAStartDate == other.OAStartDate 
                && OAEndDate == other.OAEndDate 
                && PAEnabled == other.PAEnabled 
                && PATitle == other.PATitle 
                && PAStartDate == other.PAStartDate 
                && PAEndDate == other.PAEndDate;

			// Returns whether or not the two courses are equal to the caller.
            return bol_equal;
        }
    }
}
