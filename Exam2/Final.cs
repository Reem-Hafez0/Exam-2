using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class Final : Examination
    {
        public Final(TimeSpan examTime, int questionsCount) : base(examTime, questionsCount)
        {
            Items = new List<Qitems>();
        }

        public override void DisplayExam()
        {
            int total = 0, result = 0;
            for (int index = 0; index < TotalQuestions; index++)
            {
                if (Items[index] is not null)
                {
                    Qitems item = Items[index];
                    item.Show();
                    Console.WriteLine($"Your Answer: {item.StudentAnswer}");
                    Console.WriteLine($"Correct Answer: {item.RightAnswer}");
                    Console.WriteLine("-----------------------------------------");
                    total += item.Grade;
                    if (item.RightAnswer == item.StudentAnswer)
                        result += item.Grade;
                }
                Console.WriteLine($"Your Grade : {result}/{total} ");
            }
        }
    }
}
