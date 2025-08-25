using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class mcq : Qitems
    {
        public mcq(string title, string content, int points, choice[] selections, choice correctAnswer)
            : base(title, content, points, correctAnswer)
        {
            Options = new System.Collections.Generic.List<choice>(selections);
        }

        public override void Show()
        {
            Console.WriteLine(ToString());

            if (Options != null)
            {
                for (int idx = 0; idx < Options.Count; idx++)
                {
                    Console.WriteLine(Options[idx].ToString());
                }
            }
        }
    }
}
