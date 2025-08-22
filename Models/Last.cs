using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseTracker.Models
{
    public static class Last
    {
        // Stores the last course, term, or note that was viewed, edited, or created.  This makes
        // it easy to restore the selection to the last record the user worked with.
        public static Course? course;
        public static Term? term;
        public static Note? note;

    }
}
