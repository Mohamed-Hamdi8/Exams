using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class FinalExam : Exam
    {
        #region Property
        public int TotalMarks { get; set; }
        public int Grade { get; set; }
        #endregion

        #region Method
        public override void CreateQuestion()
        {
            Questions = new Question[NoOfQuestion];

            ///Make For Loop To Input Array Of Question
            for (int i = 0; i < NoOfQuestion; i++)
            {
                ///Enter Type Of Question
                int ChooseType = Valditor.ValidateInt($"Enter The Type Of Question ({i + 1}) ==> [ MCQQuestion (1) , TrueFalseQuestion (2) ] : ", 1, 2);

                ///storage Type Of Question In Header
                if (ChooseType == 1)
                    Questions[i] = new MCQQuestion();
                else if (ChooseType == 2)
                    Questions[i] = new TrueFalseQuestion();

                Console.Clear();

                ///Enter Body Of Question
                Console.WriteLine($"{Questions[i].Header}  [{i + 1}] ");
                Console.Write($"Enter Body Of Question : ");
                Questions[i].Body = Console.ReadLine();

                ///Enter Mark Of Question 
                Questions[i].Mark = Valditor.ValidateInt("Enter Question Mark : ", 1, 100);

                ///Enter Chooses if MCQ And Right Answer For 2 Type Of Question
                switch (ChooseType)
                {
                    case 1:
                        {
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

                            break;
                        }
                    case 2:
                        {
                            Questions[i].AnswerList = new Answer[2];
                            Questions[i].AnswerList[0] = new Answer() { Id = 1, Text = "True" };
                            Questions[i].AnswerList[1] = new Answer() { Id = 2, Text = "False" };


                            ///Storge Right Answer
                            int RightAnswerId = Valditor.ValidateInt($"Enter The Right Answer Id [ True 1 | False 2 ] : ", 1, 2);
                            Questions[i].RightAnswer = new Answer() { Id = RightAnswerId, Text = RightAnswerId == 1 ? "True" : "False" };
                            break;
                        }
                }
                Console.Clear();
            }

        }
        public override void ShowExam()
        {
            if (Questions is not null)
            {
                for (int i = 0; i < Questions.Length; i++)
                {
                    Questions[i].ShowQuestion();
                    Console.WriteLine();
                    int Choose = Valditor.ValidateInt("Enter Answer Id : ", 1, Questions[i].AnswerList.Length);
                    Questions[i].UserAnswer = Questions[i].AnswerList?[Choose - 1];

                    Console.WriteLine();
                }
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
                    Console.WriteLine($"Your Answer : {Questions[i].UserAnswer.Text}");
                    Console.WriteLine($"Right Answer : {Questions[i].RightAnswer?.Text}");
                    Console.WriteLine();
                    TotalMarks += Questions[i].Mark;
                    Grade += Questions[i].UserAnswer.Id == (Questions[i].RightAnswer?.Id) ? Questions[i].Mark : 0;
                }


                Console.WriteLine($"Your Grade Is {Grade} From {TotalMarks}");
            }
        } 
        #endregion
    }
}
