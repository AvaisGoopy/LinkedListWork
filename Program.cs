using System.Collections.Generic;

namespace LinkedListWork
{
    public class Program
    {
        static void Main(string[] args)
        {
            /* Start with the empty list. */
            linkedList llist = new linkedList();

            llist.AddFirst("Help");
            llist.AddFirst("Me");
            llist.AddFirst("Natalie");
            llist.printAllNodes();

            llist.append("add at end");
            llist.printAllNodes();
            llist.insertAfter(llist, "After a node");
            llist.printAllNodes();
        }
    }
} 