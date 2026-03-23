using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter string: ");
        string input = Console.ReadLine();

        HashSet<string> currentStates = new HashSet<string>();
        currentStates.Add("q0");

        foreach (char c in input)
        {
            HashSet<string> nextStates = new HashSet<string>();

            foreach (var state in currentStates)
            {
                if (state == "q0")
                {
                    if (c == 'a' || c == 'b')
                        nextStates.Add("q0");

                    if (c == 'a')
                        nextStates.Add("q1");
                }
                else if (state == "q1")
                {
                    if (c == 'b')
                    {
                        nextStates.Add("q1");
                        nextStates.Add("q2");
                    }
                }
            }

            currentStates = nextStates;
        }

        if (currentStates.Contains("q2"))
            Console.WriteLine("Accepted");
        else
            Console.WriteLine("Rejected");
    }
}