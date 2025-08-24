using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal abstract class Question : IComparable<Question>
    {
        #region Property
        public string? Header { get; set; }
        public string? Body { get; set; }
        public int Mark { get; set; }
        public Answer[]? AnswerList { get; set; }
        public Answer? RightAnswer { get; set; }
        public Answer? UserAnswer { get; set; }
        public int TotalMarksOfQuestion { get; set; }
        public double Grade { get; set; }
        #endregion

        #region Method
        public abstract void ShowQuestion();
        public int CompareTo(Question? other)
        {
            return this.Mark.CompareTo(other?.Mark);
        }
        #endregion

    }
}
