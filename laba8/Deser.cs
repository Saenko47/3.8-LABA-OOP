using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace laba8
{
    internal class Deser: JsonSer
    {
       
        public static Student[] DeserializeCandidates()
        {
            CheckForDir();
            string jsonString = File.ReadAllText(filePath);
            if (string.IsNullOrEmpty(jsonString)) 
            { 
            return new Student[0];
            }
            Student[] candidates = JsonSerializer.Deserialize<Student[]>(jsonString);
            return candidates;
        }

        public static int GetNextId()
        {
            Student[] candidates = DeserializeCandidates();
            if (candidates.Length == 0)
            {
                return 1;
            }
            return candidates.Max(c => c.Id) + 1;
        }
    }
}
