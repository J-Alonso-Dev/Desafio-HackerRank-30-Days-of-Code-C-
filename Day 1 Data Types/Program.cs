using System;
using System.Collections.Generic;
using System.IO;

class Solution {
    static void Main(String[] args) {
        int i = 4;
        double d = 4.0;
        string s = "HackerRank ";
                   
       Console.Write((i+Convert.ToInt32(Console.ReadLine()))+"\n"+
       (d+Convert.ToDouble(Console.ReadLine())).ToString("F1")+"\n"+
       s+Console.ReadLine());
    }
}