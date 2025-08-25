using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class trueORfalse : Qitems
    {
        public trueORfalse(string title, string statement, int grade, choice correctAnswer)
            : base(title, statement, grade, correctAnswer)
        {
            Options = new List<choice>
            {
                new choice(1, "True"),
                new choice(2, "False")
            };
        }

        public override void Show()
        {
            Console.WriteLine(ToString());
            Console.WriteLine("1. True | 2. False");
        }
    }
}
