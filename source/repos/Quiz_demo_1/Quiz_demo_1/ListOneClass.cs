using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_demo_1
{
    [DataContract]
    internal class ListOneClass
    {
        [DataMember]
        public List<OneClass> list { get; set; }
        public ListOneClass()
        {
            list = new List<OneClass>();
        }
        public void Add(OneClass oneClass)
        {
            list.Add(oneClass);
        }
    }
}
