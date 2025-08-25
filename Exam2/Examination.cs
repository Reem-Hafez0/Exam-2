using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal abstract class Examination
    {
        public TimeSpan Duration { get; set; }
        public int TotalQuestions { get; set; }
        public List<Qitems> Items { get; set; }

        public Examination(TimeSpan duration, int total)
        {
            Duration = duration;
            TotalQuestions = total;
            Items = new List<Qitems>();
        }

        public abstract void DisplayExam();
    }
}
