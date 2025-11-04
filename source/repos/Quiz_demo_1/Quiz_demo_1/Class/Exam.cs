using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_demo_1
{
    [DataContract]
    internal class Exam
    {
        [DataMember]
        public string Title { get; set; }

        [DataMember]
        public List<Question> Questions { get; set; }

        public Exam()
        {
            Questions = new List<Question>();
        }
    }
}
