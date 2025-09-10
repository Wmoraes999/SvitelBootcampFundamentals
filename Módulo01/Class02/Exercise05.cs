namespace Módulo01.Class02;

public static class Exercise05
{
    public static void Run()
    {
        Console.WriteLine("Digite a temperatura: ");

        if (int.TryParse(Console.ReadLine(), out int temperature))
        {
            if (temperature <= 15)
            {
                Console.WriteLine("Está frio");
            }
            else if (temperature >= 15 && temperature <= 25)
            {
                Console.WriteLine("Está agradável");
            }
            else
            {
                Console.WriteLine("Está quente");
            }
        }
        else
        {
            Console.WriteLine("Valor inválido");
        }
    }
}