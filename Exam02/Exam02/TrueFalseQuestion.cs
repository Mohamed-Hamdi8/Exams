using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class TrueFalseQuestion : Question
    {
        #region Constructor
        public TrueFalseQuestion()
        {
            Header = "True OR False Question";
        }
        #endregion

        #region Method
        public override void ShowQuestion()
        {
            Console.WriteLine($"{Header}   Mark[{Mark}]\n\n{Body}\n\n[ True 1 | False 2 ]");
        } 
        #endregion
    }
}
