using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Quiz_demo_1
{
    [DataContract]
    internal class ListUser
    {
        [DataMember]
        public List<User> Users { get; set; }

        public ListUser()
        {
            Users = new List<User>();
        }

        public void Add(User user)
        {
            Users.Add(user);
        }
    }
}
