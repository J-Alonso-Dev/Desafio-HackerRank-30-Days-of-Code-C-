using System;
using System.Collections.Generic;
using System.IO;

class Solution {
    static void Main(String[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT. Your class should be named Solution */
        
        // Le o numero inicial de entradas no catalogo telefonico.
        int n = int.Parse(Console.ReadLine());
        
        // Cria um dicionario para armazenar os nomes e numeros de telefone.
        Dictionary<string, string> phoneBook = new Dictionary<string, string>();
        
        // Le as n entradas do catalogo telefonico.
        for (int i = 0; i < n; i++)
        {
            string[] entry = Console.ReadLine().Split(' ');
            string name = entry[0];
            string phoneNumber = entry[1];
            phoneBook[name] = phoneNumber;
        }
        
        string queryName;
        // Continua a ler as consultas ate o final da entrada.
        while ((queryName = Console.ReadLine()) != null)
        {
            // Verifica se o nome da consulta existe no catalogo telefonico.
            if (phoneBook.ContainsKey(queryName))
            {
                // Se encontrado, imprime o nome e o numero de telefone correspondente.
                Console.WriteLine(queryName + "=" + phoneBook[queryName]);
            }
            else
            {
                // Se nao for encontrado, imprime "Not found".
                Console.WriteLine("Not found");
            }
        }
    }
}