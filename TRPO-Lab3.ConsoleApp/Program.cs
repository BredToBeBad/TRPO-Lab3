
using System;
using TRPO_Lab3.Lib;

class Program
{
    static void Main()
    {
        Console.WriteLine(
            "Расчёт площади полной поверхности цилиндра");

        Console.Write("Введите радиус основания: ");

        if (!double.TryParse(
            Console.ReadLine(),
            out double radius))
        {
            Console.WriteLine("Ошибка: необходимо ввести число.");
            return;
        }

        Console.Write("Введите высоту цилиндра: ");

        if (!double.TryParse(
            Console.ReadLine(),
            out double height))
        {
            Console.WriteLine("Ошибка: необходимо ввести число.");
            return;
        }

        try
        {
            var calculator = new CylinderCalculator();

            double area =
                calculator.CalculateSurfaceArea(radius, height);

            Console.WriteLine(
                $"Площадь полной поверхности цилиндра: {area:F4}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Ошибка ввода: {ex.Message}");
        }
    }
}
