using System;
using Study.LabWork1.Features.Task1;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1()
    {
        var pixel1 = new RgbaPixel(100, 150, 200, 0.5);
        var pixel2 = new RgbaPixel(80, 120, 90, 0.3);

        var sum = pixel1 + pixel2;
        var diff = pixel1 - pixel2;
        var multiplied = pixel1 * pixel2;
        var scaled = pixel1 * 1.5;
        var divided = pixel1 / 2;

        Console.WriteLine("Task 1: RGBA Pixel");
        Console.WriteLine($"pixel1 = {pixel1}");
        Console.WriteLine($"pixel2 = {pixel2}");
        Console.WriteLine($"pixel1 + pixel2 = {sum}");
        Console.WriteLine($"pixel1 - pixel2 = {diff}");
        Console.WriteLine($"pixel1 * pixel2 = {multiplied}");
        Console.WriteLine($"pixel1 * 1.5 = {scaled}");
        Console.WriteLine($"pixel1 / 2 = {divided}");
        Console.WriteLine($"pixel1 HEX = {pixel1.ToHex()}");
        Console.WriteLine($"pixel1 HEX with alpha = {pixel1.ToHexWithAlpha()}");
        Console.WriteLine($"pixel1 == pixel2 -> {pixel1 == pixel2}");
    }

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2()
    {
        Console.WriteLine("Task 2 is not done");
    }

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3()
    {
        Console.WriteLine("Task 3 is not done");
    }
}
