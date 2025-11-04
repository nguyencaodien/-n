using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_demo_1
{
    [DataContract]
    internal class OneClass
    {
        [DataMember]
        public string name { get; set; }
        [DataMember]
        public DateTime date { get; set; }
        public OneClass()
        {
            name = string.Empty;
            date = DateTime.MinValue;
        }
    }
}
