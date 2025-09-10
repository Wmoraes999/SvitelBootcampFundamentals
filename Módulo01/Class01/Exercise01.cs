/*
    01. Olá, usuário!

    Crie um programa que solicite ao usuário que digite seu nome no console, em seguida,
    armazene esse valor em uma variável e exiba no console uma mensagem de apresentação usando
    o nome informado.
 */

namespace Módulo01.Class01;

public static class Exercise01
{
    public static void Run()
    {
        Console.WriteLine("Digite seu nome: ");
        string name = Console.ReadLine()!;

        Console.Clear();
        Console.WriteLine($"Olá, {name}");
    }
}