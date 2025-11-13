using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning11112025
{
    public class GarbageCollection_With_Dispose : IDisposable
    {
        private FileStream _file;

        public GarbageCollection_With_Dispose(string path)
        {
            _file = new FileStream(path, FileMode.Open);
        }

        public void Dispose()
        {
            // Free managed and unmanaged resources
            if (_file != null)
            {
                _file.Close();
                _file = null;
            }
            Console.WriteLine("Resources cleaned up!");
        }
    }
}
