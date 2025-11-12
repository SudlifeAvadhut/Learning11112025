using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning11112025
{
    public class Collection
    {
        public static Dictionary<int,string> _dc = new Dictionary<int,string>();

        public static Hashtable _hash = new Hashtable();

        public Collection()
        {
            _dc.Add(1, "Avadhut");
            _dc.Add(2, "John");
            _dc.Add(3, "Deo");
            _dc.Add(4, "Sharon");

            _hash.Add(1, "Avadhut");
            _hash.Add(2, "John");
            _hash.Add(3, "Deo");
            _hash.Add(4, "Sharon");
        }


    }
}
