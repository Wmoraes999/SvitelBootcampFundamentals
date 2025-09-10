/*
    03. Par ou Ímpar

    Crie um programa que solicite ao usuário que digite um número, em seguida,
    converta para int e exiba no console se o número é par ou ímpar.
 */


namespace Módulo01.Class01;

public static class Exercise03
{
    public static void Run()
    {
        Console.WriteLine("Digite um número: ");
        int number = Convert.ToInt32(Console.ReadLine()!);

        string result = (number % 2 == 0) ? "par" : "ímpar";

        Console.Clear();
        Console.WriteLine($"O número {number} é {result}.");
    }
}