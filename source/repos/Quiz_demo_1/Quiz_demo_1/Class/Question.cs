using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_demo_1
{
    [DataContract]
    internal class Question
    {
        [DataMember]
        public string Content { get; set; }

        [DataMember]
        public List<string> Options { get; set; }

        [DataMember]
        public int CorrectIndex { get; set; } // chỉ mục đáp án đúng
    }
}
