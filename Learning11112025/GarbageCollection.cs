using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning11112025
{
    public class GarbageCollection
    {
        // using block
        // try -- catch -- finally
        // destructor


        public void FileCreateAndWriteUsingBlock()
        {
            if (!System.IO.File.Exists("C:\\example.txt"))
            {
                System.IO.File.Create("C:\\example.txt").Dispose();
            } // file.Dispose() is called automatically here

            using (var file = new StreamWriter("C:\\example.txt"))
            {
                file.WriteLine("Hello, world!");
            } // file.Dispose() is called automatically here
        }

        public void FileCreateAndWriteTryCatchFinallyBlock()
        {
            FileStream file = null;
            try
            {
                file = new FileStream("data.txt", FileMode.Open);
                // Use the file
            }
            catch (IOException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                // Always runs — even if an exception occurs
                if (file != null)
                    file.Close();
            }
        }

    }
}
