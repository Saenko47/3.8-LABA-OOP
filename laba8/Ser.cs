
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba8
{
    internal class Ser: JsonSer
    {
        
        public static void SerializeCandidates(Student[] candidates)
        {
            CheckForDir();
            string jsonString = System.Text.Json.JsonSerializer.Serialize(candidates, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(filePath, jsonString);
        }
    }
}
