using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class Answer
    {
        #region Property
        public int Id { get; set; }
        public string? Text { get; set; }
        #endregion

        #region Method
        public override string ToString()
        {
            return $"{Id}.{Text}";
        } 
        #endregion

    }
}
