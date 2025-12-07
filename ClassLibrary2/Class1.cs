using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ClassLibrary2
{
    public class FileCreator
    {
        public void CreateFileStreamWriter(string filePath, string content)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                writer.WriteLine(content);
            }       
        }

        public void CreateFileWriteAllText(string filePath, string content)
        {
            File.WriteAllText(filePath, content);
        }
    }
}
