using System.Collections;
using System.Collections.Generic;
namespace ConsoleApp42
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             // without a defined number of objects in the array list ie indefinite
             ArrayList myArrayList = new ArrayList();
             // with a defined number of objects in the array list
             ArrayList myArrayList2 = new ArrayList();


             myArrayList.Add(1);
             myArrayList.Add("Hello");
             myArrayList.Add(3.14);
             myArrayList2.Add(42);
             myArrayList2.Add("World");
             myArrayList.Add(50);

             Console.WriteLine(myArrayList.Count);
             Console.WriteLine(myArrayList2.Count);
             double sum = 0;
             foreach (object obj in myArrayList)
             {
                 if (obj is int)
                 {
                     sum += Convert.ToDouble(obj);
                 }
                 else if (obj is double)
                 {
                     sum += (double)obj;
                 }
                 else if (obj is string)
                 {
                     Console.WriteLine(obj);
                 }

             }
             Console.WriteLine("Sum of numeric values: " + sum);
            */

            Hashtable studentTable = new Hashtable();

            Student stud1 = new Student(1, "Alice", 20);
            Student stud2 = new Student(2, "Bob", 22);
            Student stud3 = new Student(3, "Charlie", 21);


            // storing student objects in hashtable
            studentTable.Add(stud1.Id, stud1);
            studentTable.Add(stud2.Id, stud2);
            studentTable.Add(stud3.Id, stud3);

            // retrieving student objects from hashtable
            Student storedStudent = (Student)studentTable[1];

            Console.WriteLine("Student{0}, name{1}, GPA{2}:", storedStudent.Id, storedStudent.Name, storedStudent.Age);

            // initializing and declaring a dictionary
            Dictionary<int, String> studentDict = new Dictionary<int, String>();

            // adding items to the dictionary
            studentDict.Add(10, "Martha");
            studentDict.Add(20, "John");
            studentDict.Add(30, "Steve");
            studentDict.Add(40, "Lucy");
            studentDict.Add(50, "Emma");

            // retrieving items from the dictionary
            String studentName = studentDict[20];

            Console.WriteLine(studentName);

            // removing an item from the dictionary
            studentDict.Remove(30);

            // updating an item in the dictionary
            studentDict[20] = "Jonathan";

            // iterating through the dictionary
            foreach (KeyValuePair<int, String> students in studentDict)
            {
                Console.WriteLine($" ID: {students.Key}, Name: {students.Value}");
            }

            Console.ReadKey();
        }
        class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }

            public Student(int Id, string Name, int Age)
            {
                this.Id = Id;
                this.Name = Name;
                this.Age = Age;
            }

            
        }
    }
}
