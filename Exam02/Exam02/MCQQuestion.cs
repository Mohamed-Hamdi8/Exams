using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class MCQQuestion : Question
    {
        #region Constructor
        public MCQQuestion() { Header = "MCQ Question"; }
        #endregion

        #region Method
        public override void ShowQuestion()
        {
            if (AnswerList is not null)
            {
                Console.WriteLine($"{Header}   Mark[{Mark}]\n\n{Body}\n");
                for (int i = 0; i < AnswerList.Length; i++)
                {
                    Console.WriteLine(AnswerList[i]);
                }
            }
        } 
        #endregion
    }
}
