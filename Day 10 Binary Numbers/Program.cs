using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;



class Solution
{
    public static void Main(string[] args)
    {
        int n = Convert.ToInt32(Console.ReadLine().Trim());
        var s = Convert.ToString(n,2);
        int max=0,count=0;        

    foreach(char c in s)
    {
        count = (c=='1')?++count:0;
        max = count>max?count:max;
    }

    Console.WriteLine(max);
}
}
        
    

