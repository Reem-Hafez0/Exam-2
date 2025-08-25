using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public Examination Test { get; set; }

        public Course(int id, string name)
        {
            CourseId = id;
            CourseName = name;
        }

        public void GenerateExam()
        {
            Console.WriteLine("Enter Exam Type (1 => Written , 2 => Practical)");
            int examType = int.Parse(Console.ReadLine() ?? "2");

            Console.WriteLine("Enter Exam Duration (minutes)");
            int minutes = int.Parse(Console.ReadLine() ?? "10");

            Console.WriteLine("Enter Number Of Questions");
            int totalQs = int.Parse(Console.ReadLine() ?? "5");
            Console.Clear();

            if (examType == 1)
                Test = new Final(TimeSpan.FromMinutes(minutes), totalQs);
            else if (examType == 2)
                Test = new practical(TimeSpan.FromMinutes(minutes), totalQs);
            else
            {
                Console.WriteLine("Invalid Input");
                return;
            }

            int index = 0;
            while (index < totalQs)
            {
                int type = 1;
                if (Test is Final)
                {
                    Console.WriteLine("Enter The Question Type (1 => mcq , 2 => True/False)");
                    type = int.Parse(Console.ReadLine() ?? "1");
                    Console.Clear();
                }

                string title = $"Q{index + 1}";
                Console.WriteLine(title);

                Console.WriteLine("Enter Question Statement");
                string statement = Console.ReadLine() ?? "Invalid";

                Console.WriteLine("Enter Marks for this Question");
                int points = int.Parse(Console.ReadLine() ?? "2");

                if (type == 1)
                {
                    Console.WriteLine("Enter number of choices");
                    int count = int.Parse(Console.ReadLine() ?? "3");
                    choice[] optionArray = new choice[count];
                    for (int k = 0; k < count; k++)
                    {
                        Console.WriteLine($"Enter Choice {k + 1}");
                        string optText = Console.ReadLine() ?? "-";
                        optionArray[k] = new choice(k + 1, optText);
                    }

                    Console.WriteLine("Please Enter Correct Answer ID");
                    int correctId = int.Parse(Console.ReadLine() ?? "-1");
                    choice correctOpt = Array.Find(optionArray, x => x.Id == correctId) ?? new choice(-1, "Error!");

                    Test.Items.Add(new mcq(title, statement, points, optionArray, correctOpt));
                }
                else if (type == 2)
                {
                    Console.WriteLine("Enter Correct Answer ID (1 => True , 2 => False)");
                    int tf = int.Parse(Console.ReadLine() ?? "-1");
                    choice correctTF = new choice(tf, tf == 1 ? "True" : "False");
                    Test.Items.Add(new trueORfalse(title, statement, points, correctTF));
                }
                else
                {
                    Console.WriteLine("Invalid Input");
                }

                Console.Clear();
                index++;
            }
        }
    }
}
