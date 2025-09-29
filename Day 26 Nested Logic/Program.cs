using System;
using System.Collections.Generic;
using System.IO;
class Solution
{
    static void Main(String[] args)
    {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        string[] actualReturnDateStr = Console.ReadLine().Split(' ');
        string[] expectedReturnDateStr = Console.ReadLine().Split(' ');

        int actualDay = Convert.ToInt32(actualReturnDateStr[0]);
        int actualMonth = Convert.ToInt32(actualReturnDateStr[1]);
        int actualYear = Convert.ToInt32(actualReturnDateStr[2]);
        int expectedDay = Convert.ToInt32(expectedReturnDateStr[0]);
        int expectedMonth = Convert.ToInt32(expectedReturnDateStr[1]);
        int expectedYear = Convert.ToInt32(expectedReturnDateStr[2]);
        int fine = 0;

        if (actualYear > expectedYear)
        {
            fine = 10000;
        }
        else if (actualYear == expectedYear)
        {
            if (actualMonth > expectedMonth)
            {
                fine = 500 * (actualMonth - expectedMonth);
            }
            else if (actualMonth == expectedMonth && actualDay > expectedDay)
            {
                fine = 15 * (actualDay - expectedDay);
            }
        }

        Console.WriteLine(fine);
    }
}