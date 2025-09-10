/*
    02. Média aritmética

    Crie um programa que solicite ao usuário que digite três notas, em seguida,
    converta cada valor para double e calcule a média final. Exiba a média no console 
    formatada com duas casas decimais.
 */

namespace Módulo01.Class01;

public static class Exercise02
{
    public static void Run()
    {
        Console.WriteLine("Digite a primeira nota: ");
        double firstGrade = double.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite a segunda nota: ");
        double secondGrade = double.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite a terceira nota: ");
        double thirdGrade = double.Parse(Console.ReadLine()!);

        double average = (firstGrade + secondGrade + thirdGrade) / 3;

        Console.Clear();
        Console.WriteLine($"A média final é: {average:F2}");
    }
}