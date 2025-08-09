using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2C_Advance
{
    public class FixedSizeList<T>
    {
        public int Capacity { get; }

        private List<T> list;

        public FixedSizeList(int capacity)
        {   
            Capacity = capacity;
            list = new List<T>(capacity);
        }

        public void Add(T item)
        {
            if (item is not null) {

                if (list.Count < list.Capacity)
                {
                    list.Add(item);

                    Console.WriteLine("Item added");
                }
                else 
                { 
                    Console.WriteLine("Invalid Indices"); 
                
                }

            } 
        }

        public T Get(int index) {
        
            return list[index];
        
        }


    }
}
