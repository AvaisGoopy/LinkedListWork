using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedListWork
{
    public class Node
    {




        public Node next;
        public object data;

        public Node(object d)
        {
            data = d;
            next = null;
        }


    }
}
