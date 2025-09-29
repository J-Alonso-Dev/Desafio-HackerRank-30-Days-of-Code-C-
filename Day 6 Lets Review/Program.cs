using System;
using System.Collections.Generic;
using System.IO;

class Solution {
    static void Main(String[] args) {
        // Leitura do número de casos de teste
        int T = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < T; i++) {
            // Leitura da string para cada caso de teste
            string S = Console.ReadLine();
            string evenChars = "";
            string oddChars = "";

            // Iterar sobre a string
            for (int j = 0; j < S.Length; j++) {
                // Verificar se o índice é par
                if (j % 2 == 0) {
                    evenChars += S[j];
                } 
                // Se não, o índice é ímpar
                else {
                    oddChars += S[j];
                }
            }

            // Imprimir os caracteres pares e ímpares, separados por um espaço
            Console.WriteLine(evenChars + " " + oddChars);
        }
    }
}