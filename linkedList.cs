using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

//https://www.geeksforgeeks.org/insertion-in-linked-list/


namespace LinkedListWork
{
    public class linkedList
    {
        Node head; // head of list 


        public void AddFirst(Object data)

        {
            Node toAdd = new Node(data); //creating new node of linked list

            toAdd.data = data; //adds data from main program to list
            toAdd.next = head; //next of the new node is now the Head
            head = toAdd; //sets pointer up for next node



        }

        public void insertAfter(linkedList llist, Object val)
        {
            Node prevNode;
            prevNode = llist.head.next; //set the prevNode to the second node on the list
            //Check if the given Node is null
            if (prevNode == null)  //if the previous node is null, then display an error
            {
                Console.WriteLine("The given previous node cannot be null");
                return;
            }
            Node newNode = new Node(val);  //create a new node to add on at end of list
            newNode.next = prevNode.next; //make the next of the new node to the prevNode
            prevNode.next = newNode;  //make the next of the prev nodeto the new node
        }


        public void append(object new_data)
        {
            //If the Linked List is empty, then make the new node as head 
            if (head == null)
            {
                head = new Node(new_data);
                return;
            }


            Node temp = head; // traversing the list to get the last node

            while (temp.next != null)//if each node has something in it,
                                     //it will move to the next
            {
                temp = temp.next;
            }
            Node newNode = new Node(new_data);  //create the new node at the end
            temp.next = newNode;                //add in the data
            return;
        }

        public void printAllNodes()
        {
            Node current = head;
            while (current != null)
            {
                Console.WriteLine(current.data);
                current = current.next;
            }
        }
    }
}
