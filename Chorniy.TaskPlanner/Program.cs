using Chorniy.TaskPlanner.Domain.Models;
using Chorniy.TaskPlanner.Domain.Models.Enums;
using Chorniy.TaskPlanner.DataAccess;
using Chorniy.TaskPlanner.Domain.Logic;
using Chorniy.TaskPlanner.DataAccess.Abstractions;
using System.Linq;
using System;

internal static class Program
{
    private static IWorkItemsRepository _repository;
    private static SimpleTaskPlanner _planner;

    public static void Main(string[] args)
    {

        _repository = new FileWorkItemsRepository();
        _planner = new SimpleTaskPlanner(_repository);

        Console.WriteLine("---- Планувальник Задач .NET v2.0 ----");
        Console.WriteLine($"Завантажено задач з файлу: {_repository.GetAll().Length}");

        while (true)
        {
            DisplayMenu();

            string command = Console.ReadLine()?.ToUpper();

            switch (command)
            {

                case "A":
                    AddWorkItem();
                    break;

                case "B":
                    BuildPlan();
                    break;


                case "M":
                    MarkCompleted();
                    break;


                case "R":
                    RemoveWorkItem();
                    break;

                case "Q": 
                    Console.WriteLine("Збереження змін і вихід...");
                    _repository.SaveChanges();
                    return;

                default:
                    Console.WriteLine("Невідома команда. Спробуйте ще.");
                    break;
            }
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("\n----------------------------------");
        Console.WriteLine("[A]dd work item (Додати задачу)");
        Console.WriteLine("[B]uild a plan (Побудувати план)");
        Console.WriteLine("[M]ark work item as completed (Позначити виконаною)");
        Console.WriteLine("[R]emove a work item (Видалити задачу)");
        Console.WriteLine("[Q]uit the app (Вихід)");
        Console.Write("Ваш вибір: ");
    }

    private static void BuildPlan()
    {
        Console.WriteLine("\n--- ПЛАН ВИКОНАННЯ (Сортування та фільтрація) ---");

        var plan = _planner.CreatePlan();

        if (plan.Length == 0)
        {
            Console.WriteLine("Немає незавершених завдань для планування.");
            return;
        }

        foreach (var item in plan)
        {
           
            string shortId = item.Id.ToString().Substring(0, 8);
            Console.WriteLine($"[{shortId}] {item.ToString()}");
        }
    }

   
    private static WorkItem GetWorkItemByIdInput(string idInput)
    {
        if (string.IsNullOrWhiteSpace(idInput)) return null;

        
        if (Guid.TryParse(idInput, out Guid fullId))
        {
            return _repository.Get(fullId);
        }

       
        string searchString = idInput.Trim().ToUpperInvariant();

        if (searchString.Length != 8) 
        {
            
            return null;
        }

        return _repository.GetAll()
                          .FirstOrDefault(item => item.Id.ToString().ToUpperInvariant().StartsWith(searchString));
    }


    private static void MarkCompleted()
    {
        Console.Write("Введіть ID завдання (8 символів або повний GUID), яке потрібно позначити як виконане: ");
        string input = Console.ReadLine();

        WorkItem item = GetWorkItemByIdInput(input);

        if (item != null)
        {
           
            if (item.IsCompleted)
            {
                Console.WriteLine($"Завдання '{item.Title}' вже було виконане раніше.");
                return;
            }

            item.IsCompleted = true;
            _repository.Update(item);
            _repository.SaveChanges();
            string shortId = item.Id.ToString().Substring(0, 8);
            Console.WriteLine($"Завдання '{item.Title}' ({shortId}) позначено як виконане та збережено.");
        }
        else
        {
            
            if (Guid.TryParse(input, out _) || (input?.Length == 8))
            {
                Console.WriteLine("Завдання з таким ID не знайдено.");
            }
            else
            {
                Console.WriteLine("Некоректний формат ID. Очікується 8 символів ID або повний GUID.");
            }
        }
    }


    private static void RemoveWorkItem()
    {
        Console.Write("Введіть ID завдання (8 символів або повний GUID), яке потрібно видалити: ");
        string input = Console.ReadLine();

        WorkItem itemToRemove = GetWorkItemByIdInput(input);

        if (itemToRemove != null)
        {
            Guid id = itemToRemove.Id; 

            if (_repository.Remove(id))
            {
                _repository.SaveChanges();
                Console.WriteLine($"Завдання з ID {id.ToString().Substring(0, 8)} видалено та збережено.");
            }
            else
            {
                
                Console.WriteLine("Завдання з таким ID не знайдено.");
            }
        }
        else
        {
           
            if (Guid.TryParse(input, out _) || (input?.Length == 8))
            {
                Console.WriteLine("Завдання з таким ID не знайдено.");
            }
            else
            {
                Console.WriteLine("Некоректний формат ID. Очікується 8 символів ID або повний GUID.");
            }
        }
    }


    private static void AddWorkItem()
    {

        Console.WriteLine("\n*** Введення нової задачі ***");

        Console.Write("1. Назва (Title): ");
        string title = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("[Помилка] Назва не може бути пустою.");
            return;
        }


        WorkItem newItem = new WorkItem { Title = title };


        Console.Write("2. Кінцевий термін (Due Date, напр. 01.01.2025): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime dueDate))
        {
            newItem.DueDate = dueDate;
        }
        else
        {

            Console.WriteLine($"  [Попередження] Невірний формат дати. Встановлено: {newItem.DueDate.ToShortDateString()}");
        }


        Console.Write($"3. Пріоритет ({string.Join(", ", Enum.GetNames<Priority>())}): ");
        if (Enum.TryParse(Console.ReadLine(), true, out Priority priority))
        {
            newItem.Priority = priority;
        }
        else
        {

            Console.WriteLine("  [Попередження] Невірний пріоритет. Встановлено None.");
        }


        Console.Write("4. Опис (Description): ");
        newItem.Description = Console.ReadLine() ?? string.Empty;


        Guid newId = _repository.Add(newItem);


        _repository.SaveChanges();
        Console.WriteLine($"Завдання '{title}' додано (ID: {newId.ToString().Substring(0, 8)}) та збережено.");
    }
}