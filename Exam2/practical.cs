using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class practical : Examination
    {
        public practical(TimeSpan examDuration, int questionsCount) : base(examDuration, questionsCount)
        {
            Items = new List<Qitems>();
        }

        public override void DisplayExam()
        {
            int idx = 0;
            while (idx < TotalQuestions)
            {
                if (Items[idx] != null)
                {
                    Qitems element = Items[idx];
                    Console.WriteLine($"Correct Answer : {element.RightAnswer}");
                }
                idx++;
            }
        }
    }
}
