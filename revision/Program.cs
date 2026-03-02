using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace revision
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> students = new List<string>();
            menu choice;
            do
            {
                Console.WriteLine("1.add student name:");
                Console.WriteLine("2.show all studennt names");
                Console.WriteLine("3.Exit");
                Console.WriteLine("pick a number1-3");

                choice = (menu)Convert.ToInt32(Console.ReadLine());
                if (choice == menu.student)
                {
                    Console.WriteLine("type the name off the student you want to add");
                    string nameAdd = Console.ReadLine();
                    students.Add(nameAdd);

                }
                else if (choice == menu.show)
                {
                    foreach(string n in students)
                    {
                        Console.WriteLine(n);
                    }
                }
                
            } while (choice!=menu.exit);

        }
        enum menu
        {
            student=1,
            show,
            exit
        }
    }
}
