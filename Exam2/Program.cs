namespace Exam2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Course course = new Course(1, "Mathematics");
            course.GenerateExam();

            Console.WriteLine("Do you want to start the exam? (Y/N)");
            char reply = char.Parse(Console.ReadLine() ?? "N");

            if (reply == 'Y' || reply == 'y')
            {
                DateTime begin = DateTime.Now;
                Examination exam = course.Test;

                if (exam != null)
                {
                    int idx = 0;
                    do
                    {
                        if (DateTime.Now - begin >= exam.Duration)
                        {
                            Console.WriteLine("Time is up! Exam ended.");
                            break;
                        }

                        Console.WriteLine(exam is Final
                            ? "---------------WRITTEN EXAM---------------"
                            : "---------------PRACTICAL EXAM---------------");

                        Console.WriteLine($"Exam Duration {exam.Duration.TotalMinutes} Minutes    {idx + 1}/{exam.TotalQuestions} Question");

                        Qitems q = exam.Items[idx];
                        q.Show();

                        int chosenId = int.Parse(Console.ReadLine() ?? "-1");
                        q.StudentAnswer = q.Options.Find(x => x.Id == chosenId) ?? new choice(chosenId, "Invalid");

                        Console.Clear();
                        idx++;
                    }
                    while (idx < exam.TotalQuestions);
                }

                exam.DisplayExam();

                DateTime finish = DateTime.Now;
                TimeSpan elapsed = finish - begin;

                Console.WriteLine($"Time taken: {elapsed:hh\\:mm\\:ss}");
                Console.WriteLine("Thank You");
            }
        }
    }
}
