using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp40
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> patients = new Queue<string>();
            {
                patients.Enqueue("aaliya");
                patients.Enqueue("muskaan");
                patients.Enqueue("rabiya");
                patients.Enqueue("mahrukh");

                foreach (var patient in patients)
                {
                    Console.WriteLine(patient);
                }
            
                

                    Console.WriteLine(" Press 1 to add patient");
                    Console.WriteLine("press 2 to remove treated patient");
                    Console.WriteLine("press 3 for waiting patients");
                    Console.WriteLine("press 4 to Count");
                    
                    int choice = int.Parse(Console.ReadLine());
              

                    if (choice == 1)
                    {
                        Console.WriteLine("enter the patients name");
                        string name = (Console.ReadLine());
                        patients.Enqueue(name);

                    foreach (var patient in patients)
                    {
                        Console.WriteLine(patient);
                    }

                }
                    if (choice == 2)
                    {
                        Console.WriteLine("enter the patient to be treated");
                        string treated = (Console.ReadLine());
                        Console.WriteLine(treated);
                    }
                    if (choice == 3)
                    {
                        Console.WriteLine("enter the patient to be waited");
                        string waited = (Console.ReadLine());
                        Console.WriteLine(waited);
                    }
                    if (choice == 4)
                    {
                        Console.WriteLine(patients.Count);
                    }
               
                }



                    
          
                




            
        }
    }
}
