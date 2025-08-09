using System.Collections;

namespace Assignment2C_Advance
{
    internal class Program
    {

        #region Question1 Method
        static void Reverse(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;

            while (left < right)
            {
                // Swap elements
                int temp = (int)list[left]!;
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }

        #endregion

        #region Question5 Methods

        static int[] ReverseArray(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {
                // Swap elements
                int temp = (int)array[left]!;
                array[left] = array[right];
                array[right] = temp;

                left++;
                right--;
            }

            return array;
        }

        static String IsPalindrome(int[] array)
        {
            int count = 0;
            int[] arr = (int[])array.Clone();

            int[] reversedArray = ReverseArray(array);

            for (int i = 0; i< reversedArray.Length; i++) {

                if (reversedArray[i] != arr[i]) { 
                
                    count++;
                }
            
            }

            if (count == 0) return "Yes";
            else return "No";
             
        }

        #endregion

        #region Question6 Methods
        public static int[] RemoveDuplicates(int[] array)
        {
            int[] distinctArray = array.Distinct().ToArray();

            return distinctArray;
        }

        #endregion

        #region Question7
        public static void RemoveOddNumbers(ArrayList list) {

            for (int i = 0; i < list.Count; i++)
            {

                if ((int?)list[i] % 2 != 0)
                {

                    list.Remove(list[i]);

                }

            }


        }
        #endregion

        static void Main(string[] args)
        {

            #region Question1
            /*
             	You are given an ArrayList containing a sequence of elements.
                try to reverse the order of elements in the ArrayList in-place(in the same arrayList)
                without using the built-in Reverse. Implement a function that takes the ArrayList as input
                and modifies it to have the reversed order of elements.
             */

            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Before reverse:");
            //foreach (int num in numbers)
            //    Console.Write(num + " ");

            //Reverse(numbers);

            //Console.WriteLine("\nAfter reverse:");
            //foreach (int num in numbers)
            //    Console.Write(num + " ");


            #endregion

            #region Question2
            /*
                You are given a list of integers.
                Your task is to find and return a new list containing only the even numbers from the given list.
             */

            //List<int> numbers2 = new List<int>() { 1,2,3,4,5,6 };

            //List<int> evenNumbers = new List<int>();

            //for (int i = 0; i < numbers2.Count; i++) {

            //    if (numbers2[i] % 2 == 0) { 
            //        evenNumbers.Add(numbers2[i]);
            //    }
            //}

            //foreach (int num in evenNumbers) Console.Write(num + " ");



            #endregion

            #region Question3
            /*
             implement a custom list called FixedSizeList<T> with a predetermined capacity.
             This list should not allow more elements than its capacity and should provide clear
             messages if one tries to exceed it or access invalid indices.
             */
            //FixedSizeList<int> list = new FixedSizeList<int>(3);
            //list.Add(1);
            //list.Add(2);
            //list.Add(3);
            //Console.WriteLine(list.Get(0));
            //Console.WriteLine(list.Get(1));
            //Console.WriteLine(list.Get(2));
            //list.Add(4);    // invalid Indices
            //list.Add(5);    // invalid Indices

            #endregion

            #region Question4
            /*
             	Given an array  consists of  numbers with size N and number of queries,
                in each query you will be given an integer X,
                and you should print how many numbers in array that is greater than  X.
             */

            #endregion

            #region Question5
            /*
               Given a number N and an array of N numbers. Determine if it's palindrome or not.
            */

            //int[] arr = { 1, 3, 2, 3, 1};

            //Console.WriteLine(IsPalindrome(arr));

            #endregion

            #region Question6
            /*
            Given an array, implement a function to remove duplicate elements from an array.
            */
            //int[] array = { 1, 3, 2, 3, 4, 5, 6, 7, 8, 9 };

            //int[] array2 = RemoveDuplicates(array);



            #endregion

            #region Question7
            /*
              Given an array list , implement a function to remove all odd numbers from it 
            */

            //ArrayList list = new ArrayList() {1,2,3,4,5,6,7 , 8};

            //RemoveOddNumbers(list);

            //foreach (int i in list) Console.WriteLine(i + " ");





            #endregion

        }

    }
}

