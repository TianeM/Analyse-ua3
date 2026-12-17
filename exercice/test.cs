// Fichier de code simple : test.cs
// Version modifiée (branche1)
using System;

class Test
{
    // Retourne la somme de deux nombres
    static int Addition(int a, int b)
    {
        return a + b;
    }

    // Nouvelle méthode ajoutée dans branche1
    static int Multiplication(int a, int b)
    {
        return a * b;
    }

    static void Main()
    {
        Console.WriteLine("Bonjour, ceci est le fichier test !");
        Console.WriteLine("2 + 3 = " + Addition(2, 3));
        Console.WriteLine("Nouvelle méthode ajoutée dans branche1 : 4 x 5 = " + Multiplication(4, 5));
    }
}