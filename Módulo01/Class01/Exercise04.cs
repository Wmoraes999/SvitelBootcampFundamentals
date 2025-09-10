/*
    04. Conversor de Temperatura

    Crie um programa que solicite ao usuário que informe a temperatura em graus Celsius,
    em seguida, converta para double  e calcule a temperatura em Fahrenheit. Exiba a temperatura
    em Fahrenheit formatada com duas casas decimais.
 */

namespace Módulo01.Class01;

public static class Exercise04
{
    public static void Run()
    {
        Console.WriteLine("Informe a temperatura em graus Celsius: ");
        int celsius = int.Parse(Console.ReadLine()!);

        double fahrenheit = (celsius * 9 / 5) + 32;

        Console.Clear();
        Console.WriteLine($"A temperatura em Fahrenheit é: {fahrenheit:F2}°F");
    }
}