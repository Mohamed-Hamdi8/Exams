
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal abstract class Exam
    {
        #region Property
        public TimeSpan TimeOfExam { get; set; }
        public int NoOfQuestion { get; set; }
        public Question[]? Questions { get; set; }
        #endregion

        #region Method
        public abstract void CreateQuestion();
        public abstract void ShowExam();
        public abstract void ShowResultOfExam();
        #endregion
    }
}
