using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class Subject
    {
        #region Property
        public int Id { get; set; }
        public string? Name { get; set; } 
        public Exam? Exam { get; set; }
        #endregion

        #region Constructor
        public Subject(int id, string name)
        {
            Id = id;
            Name = name;
        }
        #endregion

        #region Method
        public void CreateExam()
        {
            int Choose = Valditor.ValidateInt($"Enter The Type Of Exam ==> [ Practical Exam (1) , Final Exam (2) ] : ", 1, 2);
            int TimeOfExam = Valditor.ValidateInt($"Enter The Time Of Exam [ 30 : 180 ] : ", 30, 180);
            int NoOfQuestion = Valditor.ValidateInt($"Enter The Number Of Question : ", 1, 30);
            Console.Clear();
            switch (Choose)
            {
                case 1:
                    {
                        Exam = new PracticalExam() { TimeOfExam = TimeSpan.FromMinutes(TimeOfExam),NoOfQuestion = NoOfQuestion };
                        break;
                    }
                case 2:
                    {
                        Exam = new FinalExam() { TimeOfExam = TimeSpan.FromMinutes(TimeOfExam), NoOfQuestion = NoOfQuestion };
                        break;
                    }
            }
            Exam?.CreateQuestion();
        }
        #endregion
    }
}
