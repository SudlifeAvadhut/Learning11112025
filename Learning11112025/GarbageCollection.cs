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
            }

            using (var file = new StreamWriter("C:\\example.txt"))
            {
                file.WriteLine("Hello, world!");
            }
        }

        public void FileCreateAndWriteTryCatchFinallyBlock()
        {
            FileStream file = null;
            try
            {
                file = new FileStream("data.txt", FileMode.Open);
                // Do something with the file
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("File not found: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
            }
            finally
            {
                if (file != null)
                    file.Dispose(); // Cleanup
                Console.WriteLine("Finally block executed.");
            }
        }
    }
}
