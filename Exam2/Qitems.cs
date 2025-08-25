using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal abstract class Qitems
    {
        public string Title { get; set; }
        public string Statement { get; set; }
        public int Grade { get; set; }
        public List<choice> Options { get; set; }

        public choice RightAnswer { get; set; }
        public choice StudentAnswer { get; set; } = new choice(0, "-");

        public Qitems(string title, string statement, int grade, choice rightAnswer)
        {
            Title = title;
            Statement = statement;
            Grade = grade;
            RightAnswer = rightAnswer;
        }

        public override string ToString()
        {
            return $"{Title}\n{Statement}    {Grade} Marks";
        }

        public abstract void Show();
    }
}
