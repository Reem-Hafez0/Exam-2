using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class choice
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public choice(int id, string text)
        {
            Id = id;
            Text = text;
        }

        public override string ToString()
        {
            return $"{Id}. {Text}";
        }

        public static bool operator == (choice first, choice second)
        {
            if (ReferenceEquals(first, null) && ReferenceEquals(second, null)) return true;
            if (ReferenceEquals(first, null) || ReferenceEquals(second, null)) return false;
            return first.Id == second.Id;
        }

        public static bool operator !=(choice first, choice second)
        {
            return !(first == second);
        }
    }
}
