using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace TermPlanner.Models
{

    /// <summary>
    /// This defines both the Term class and all the columns it'll occupy in the SQLite Terms 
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


        public Term()
        {
            ID = 0;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now;
            Title = "";

        }


        public Term(DateTime StartDate, DateTime EndDate, String Title)
        {
            ID = 0;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.Title = Title;

        }
    }
}
