namespace Exam02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(7777,"math");
            subject.CreateExam();
            Console.Clear();
            string input;
            do
            {
                Console.WriteLine("Do You Want Start Exam [Yes , No ] : ");
                input = Console.ReadLine().ToLower();

            } while (input != "yes" && input != "no");
            Console.Clear();
            if (input == "yes")
            {
                subject.Exam?.ShowExam();
                Console.Clear();
                Console.WriteLine("********YOUR RESULT********");
                subject.Exam?.ShowResultOfExam();
            }
            else if (input == "no")
            {
                Console.WriteLine("Your Exam Is Created Succsefully !");
            }

        }
    }
}
