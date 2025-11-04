using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_demo_1
{
    internal class DataHelper
    {
        public static void SaveData<T>(string filepath, T data)
        {
            DataContractSerializer serializer = new DataContractSerializer(typeof(T));
            using (FileStream fs = new FileStream(filepath, FileMode.Create))
            {
                serializer.WriteObject(fs, data);
            }
        }

        public static T LoadData<T>(string filepath)
        {
            if (!File.Exists(filepath))
                return default(T);

            DataContractSerializer serializer = new DataContractSerializer(typeof(T));
            using (FileStream fs = new FileStream(filepath, FileMode.Open))
            {
                return (T)serializer.ReadObject(fs);
            }
        }
    }
}
