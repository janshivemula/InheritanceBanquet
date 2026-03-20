using System;
using System.Collections.Generic;
using System.Text;

namespace Banquet
{
    internal class TotalEarnings
    {
        static void Main(string[] args)
        {
           /* Event e = new Event(1, "Wedding", 200, 170);
            Console.WriteLine("Total Earnings : " + e.CalculateEarnings());
            e.Display();
            Console.WriteLine();

            Exhibition eb = new Exhibition(2, "Fair", 250, 25, 500);
            Console.WriteLine("Exhibition Earning : " + eb.CalculateEarnings());
            eb.Display();
            Console.WriteLine();

            Banquet b1 = new Event(3, "Naming Ceremony", 250, 170);
            b1.Display();
            Console.WriteLine();

            Banquet b2 = new Exhibition(4, "Mirror House", 300, 40, 400);
            b2.Display();
            Console.WriteLine();

            PartTimeEmployee p = new PartTimeEmployee(5, "Help", 0, 5, 200);
            Console.WriteLine("PartTime Employee Details");
            p.Display();*/

            Banquet[] b =new  Banquet[3];
            // GenerateBanquets(b);

            //GenerateEventExhibition(b);
            GenerateEventExhibition(b);



            /*static void GenerateBanquets(Banquet[] b)
            {
                Console.WriteLine("Enter the Details : ");

                for (int i = 0; i < 3; i++)
                {
                    
                    Console.WriteLine("Enter Banquet Id : ");
                    int id = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Banquet Name : ");
                    string name = Console.ReadLine();
                    Console.WriteLine("Enter Banquet Capacity : ");
                    int capacity = int.Parse(Console.ReadLine());

                    b[i] = new Banquet(id, name, capacity);
                    b[i].CalculateEarnings();
                    Console.WriteLine("Earnings : " + b[i].CalculateEarnings);
                }

                }
            static void GenerateEventExhibition(Banquet[] b)
            {
                b[0] = new Event(101, "Consert", 230, 150);
                b[1] = new Exhibition(102, "SkinCare Products Exhibition", 300, 40, 400);

                for(int i = 0; i < 3; i++)
                {
                    Console.WriteLine("Earnings : " + b[i].CalculateEarnings());
                    b[i].Display();
                }


            }*/
            static void GenerateEventExhibition(Banquet[] b)
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("1.Event");
                    Console.WriteLine("2.Exhibition");
                    Console.WriteLine("Enter your Choice : ");
                    int choice = int.Parse(Console.ReadLine());

                    Console.Write("Enter Banquet Id: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Enter Banquet Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter Capacity: ");
                    int capacity = Convert.ToInt32(Console.ReadLine());

                    if (choice == 1)
                    {
                        Console.Write("Enter Total Pax: ");
                        int pax = int.Parse(Console.ReadLine());
                        b[i] = new Event(id, name, capacity, pax);
                    }
                    else
                    {
                        Console.Write("Enter Total Stalls: ");
                        int stalls = int.Parse(Console.ReadLine());

                        Console.Write("Enter Stall Rent: ");
                        int rent = int.Parse(Console.ReadLine());

                        b[i] = new Exhibition(id, name, capacity, stalls, rent);
                    }
                }

                for(int i = 0; i < 3;  i++)
                {
                    b[i].Display();
                    Console.WriteLine("Total Earnings: " + b[i].CalculateEarnings());
                    Console.WriteLine();
                }
            }
        }
 



    }
    }

