using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class PracticalExam : Exam
    {
        #region Method
        public override void CreateQuestion()
        {
            Questions = new Question[NoOfQuestion];

            ///Make For Loop To Input Array Of Question
            for (int i = 0; i < NoOfQuestion; i++)
            {
                Questions[i] = new MCQQuestion();

                ///Enter Body Of Question
                Console.WriteLine($"{Questions[i].Header}  [{i + 1}] ");
                Console.Write($"Enter Body Of Question : ");
                Questions[i].Body = Console.ReadLine();

                ///Enter Mark Of Question 
                Questions[i].Mark = Valditor.ValidateInt("Enter Question Mark : ", 1, 100);

                ///Enter Chooses 
                ///Set Number Of Chooses
                int Choose = Valditor.ValidateInt($"How Many Chooses You Want To Set: ", 2, 4);
                Questions[i].AnswerList = new Answer[Choose];

                ///input Chooses
                for (int j = 0; j < Choose; j++)
                {
                    Console.Write($"Choice ({j + 1}) : ");
                    Questions[i].AnswerList[j] = new Answer() { Id = j + 1, Text = Console.ReadLine() };
                }

                ///Storge Right Answer
                int RightAnswerId = Valditor.ValidateInt($"Enter The Right Answer Id : ", 1, Choose);
                Questions[i].RightAnswer = Questions[i].AnswerList?[RightAnswerId - 1];

            }
        }

        public override void ShowExam()
        {
            if (Questions is not null)
                for (int i = 0; i < Questions.Length; i++)
                {
                    Questions[i].ShowQuestion();
                    Console.WriteLine();
                    int Choose = Valditor.ValidateInt("Enter Answer Id : ", 1, (Questions[i].AnswerList.Length));
                    Questions[i].UserAnswer = Questions[i].AnswerList?[Choose - 1];
                    Console.WriteLine();
                }
        }

        public override void ShowResultOfExam()
        {
            if (Questions is not null)
            {
                for (int i = 0; i < Questions.Length; i++)
                {
                    Questions[i].ShowQuestion();
                    Console.WriteLine();
                    Console.WriteLine($"Right Answer : {Questions[i].RightAnswer?.Text}");
                    Console.WriteLine();
                }
            }
        } 
        #endregion
    }
}
