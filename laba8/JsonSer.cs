using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba8
{
    abstract class JsonSer
    {
        protected const string filePath = "Content/student.json";
        protected static void CheckForDir()
        {
            System.IO.Directory.CreateDirectory("Content");
            if (!System.IO.File.Exists(filePath))
            {
                using (System.IO.File.Create(filePath)) { }
            }
        }
    }
}
