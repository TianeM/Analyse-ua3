// Fichier de code simple : test.cs
// Version initiale (branche main)
using System;

class Test
{
    // Retourne la somme de deux nombres
    static int Addition(int a, int b)
    {
        return a + b;
    }

    static void Main()
    {
        Console.WriteLine("Bonjour, ceci est le fichier test !");
        Console.WriteLine("2 + 3 = " + Addition(2, 3));
    }
}
