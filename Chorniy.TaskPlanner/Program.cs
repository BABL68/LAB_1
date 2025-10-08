using System;
using System.Collections.Generic;
using System.Linq;
using Chorniy.TaskPlanner.Domain.Models;
using Chorniy.TaskPlanner.Domain.Models.Enums;
using Chorniy.TaskPlanner.Domain.Logic;


internal static class Program
{
    public static void Main(string[] args)
    {

        List<WorkItem> items = new List<WorkItem>();
        Console.WriteLine("--- Планувальник Задач .NET ---");
        Console.WriteLine("Введіть задачі по одній. Натисніть Enter без назви для завершення.");

        while (true)
        {
            Console.WriteLine("\n*** Введення нової задачі ***");

            
            Console.Write("1. Назва (Title): ");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                break;
            }

            WorkItem newItem = new WorkItem { Title = title };


            Console.Write("2. Кінцевий термін (Due Date, напр. 01.01.2025): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime dueDate))
            {
                newItem.DueDate = dueDate;
            }
            else
            {
                Console.WriteLine("  [Попередження] Невірний формат дати. Встановлено сьогоднішню дату.");
                newItem.DueDate = DateTime.Today;
            }


            Console.Write($"3. Пріоритет ({string.Join(", ", Enum.GetNames<Priority>())}): ");
            if (Enum.TryParse(Console.ReadLine(), true, out Priority priority))
            {
                newItem.Priority = priority;
            }
            else
            {
                Console.WriteLine("  [Попередження] Невірний пріоритет. Встановлено None.");
                newItem.Priority = Priority.None;
            }


            Console.Write("4. Опис (Description): ");
            newItem.Description = Console.ReadLine() ?? string.Empty;

            newItem.CreationDate = DateTime.Now;
            items.Add(newItem);
        }

        if (items.Count == 0)
        {
            Console.WriteLine("\nСписок задач порожній. Завершення програми.");
            Console.ReadKey();
            return;
        }


        SimpleTaskPlanner planner = new SimpleTaskPlanner();


        WorkItem[] sortedItems = planner.CreatePlan(items.ToArray());

        // Крок 10.c.iii: Виведення результату
        Console.WriteLine("\n==================================");
        Console.WriteLine("Впорядкований список задач (від найважливіших):");
        Console.WriteLine("==================================");

        foreach (var item in sortedItems)
        {
            Console.WriteLine(item.ToString());

            Console.WriteLine("==================================");
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}