using System.Runtime.CompilerServices;

namespace MenuOptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();


            for (int b = 0; b >= 0; b++)
            {
                Console.WriteLine("Menu options : ");
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - Display the index of Searched number");
                Console.WriteLine("C - Clearing the list ");
                Console.WriteLine("Q - Quit");
                Console.Write("Enter your choice: ");
                Char choice = Convert.ToChar(Console.ReadLine());
                char ch = char.ToLower(choice);



                switch (ch)
                {
                    case 'p':
                        if (list.Count != 0)
                        {

                            for (int i = 0; i < list.Count; i++)
                            {

                                Console.WriteLine(list[i]);
                            }

                        }
                        else
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        break;


                    case 'a':
                        Console.Write("Enter an integer to add :");
                        list.Add(Convert.ToInt32(Console.ReadLine()));


                        break;


                    case 'm':
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {

                            Double avg = 0.00;

                            for (int i = 0; i < list.Count; i++)
                            {
                                avg += list[i];

                            }
                            Console.WriteLine($"the MEAN is : {avg / list.Count}");
                        }


                        break;



                    case 's':


                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {

                            int less = list[0];
                            for (int i = 1; i < list.Count; i++)
                            {
                                if (less > list[i])
                                {
                                    less = list[i];
                                }
                            }
                            Console.WriteLine($"the smallest number is :{less}");
                        }
                        break;



                    case 'l':

                        if (list.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {

                            int more = list[0];
                            for (int i = 1; i < list.Count; i++)
                            {
                                if (more < list[i])
                                {
                                    more = list[i];
                                }
                            }
                            Console.WriteLine($"the largest number is :{more}");
                        }
                        break;

                    case 'f':
                        Console.Write("please enter the number: ");
                        int ss = Convert.ToInt32(Console.ReadLine());

                        for (int i = 0; i < list.Count; i++)
                        {
                            if (ss == list[i])
                            {
                                Console.WriteLine($"the index of the searched number is : {i}");

                            }
                        }
                        break;


                    case 'c':

                        for (int i = 0; i < list.Count; i++)
                        {
                            list.Clear();

                        }
                        Console.WriteLine("List is cleared");



                        break;




                    case 'q':
                        Console.WriteLine("Goodbye");
                        return;
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;



                }


            }


        }
    }
}
