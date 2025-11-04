using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_demo_1
{
    [DataContract]
    internal class ListExam
    {
        [DataMember]
        public List<Exam> exams {get;set;}
        public ListExam()
        {
            exams = new List<Exam>();
        }
        public void Add(Exam exam)
        {
            exams.Add(exam);
        }
        public int Count()
        {
            return exams.Count;
        }
    }
}
