using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

enum Priority
{
    Low,
    Medium,
    High
}

class Program
{
    static void Main(string[] args)
    {
        bool exitMainWindow = false;

        while (!exitMainWindow)
        {
            ShowMainMenu();
            string mainChoice = Console.ReadLine();

            switch (mainChoice)
            {
                case "1":
                    RunTaskManagementSystem();
                    break;

                case "2":
                    RunStudentGradeManagementSystem();
                    break;

                case "3":
                    RunSimpleBankingSystem();
                    break;

                case "4":
                    exitMainWindow = true;
                    ExitSystem();
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please select 1-4.");
                    break;
            }
        }
    }

    // ================= SIMPLE BANKING SYSTEM =================
    static void RunSimpleBankingSystem()
    {
        double balance = 0.0;
        int correctPin = 1234;
        int attempts = 3;

        Console.WriteLine("\n=== Welcome to Simple Bank System ===");

        // ---------- LOGIN ----------
        while (attempts > 0)
        {
            Console.Write("Enter your PIN: ");
            if (int.TryParse(Console.ReadLine(), out int enteredPin) && enteredPin == correctPin)
            {
                Console.WriteLine("Login successful!");
                break;
            }
            else
            {
                attempts--;
                Console.WriteLine($"Incorrect PIN. Attempts remaining: {attempts}");
            }
        }

        if (attempts == 0)
        {
            Console.WriteLine("Account locked due to multiple incorrect attempts.");
            return;
        }

        bool exitBanking = false;

        // ---------- BANK MENU ----------
        while (!exitBanking)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n******************************");
            Console.WriteLine("     SIMPLE BANKING SYSTEM     ");
            Console.WriteLine("******************************");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Balance Inquiry");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");
            Console.ResetColor();

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter amount to deposit: ");
                    if (double.TryParse(Console.ReadLine(), out double deposit) && deposit > 0)
                    {
                        balance += deposit;
                        Console.WriteLine($"Deposit successful. New balance: {balance}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount.");
                    }
                    break;

                case 2:
                    Console.Write("Enter amount to withdraw: ");
                    if (double.TryParse(Console.ReadLine(), out double withdraw) && withdraw > 0)
                    {
                        if (withdraw <= balance)
                        {
                            balance -= withdraw;
                            Console.WriteLine($"Withdrawal successful. Remaining balance: {balance}");
                        }
                        else
                        {
                            Console.WriteLine("Error: Insufficient balance.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount.");
                    }
                    break;

                case 3:
                    Console.WriteLine($"Current Balance: {balance}");
                    break;

                case 4:
                    exitBanking = true;
                    Console.WriteLine("Exiting Simple Banking System...");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            if (!exitBanking)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }

    // ================= MAIN MENU =================
    static void ShowMainMenu()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n==========================================================");
        Console.WriteLine("     List of Projects     ");
        Console.WriteLine("==========================================================");
        Console.WriteLine("1. Task Management System");
        Console.WriteLine("2. Student Grading System");
        Console.WriteLine("3. Simple Banking System");
        Console.WriteLine("4. Exit");
        Console.Write("Choose an option: ");
        Console.ResetColor();
    }

    // ================= TASK MANAGEMENT SYSTEM =================
    static void RunTaskManagementSystem()
    {
        TaskItem.LoadTasksFromFile();
        bool exitTMS = false;

        while (!exitTMS)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n******************************");
            Console.WriteLine("     TASK MANAGEMENT SYSTEM     ");
            Console.WriteLine("******************************");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View All Tasks");
            Console.WriteLine("3. Mark Task as Completed");
            Console.WriteLine("4. Delete Task");
            Console.WriteLine("5. Filter Tasks by Priority");
            Console.WriteLine("6. Sort Tasks by Due Date");
            Console.WriteLine("7. Save Task to File");
            Console.WriteLine("8. Exit");
            Console.Write("Choose an option: ");
            Console.ResetColor();

            string choiceTMS = Console.ReadLine();

            switch (choiceTMS)
            {
                case "1": TaskItem.AddTask(); break;
                case "2": TaskItem.ViewAllTasks(); break;
                case "3": TaskItem.MarkTaskCompleted(); break;
                case "4": TaskItem.DeleteTask(); break;
                case "5": TaskItem.FilterTasksByPriority(); break;
                case "6": TaskItem.SortTasksByDueDate(); break;
                case "7": TaskItem.SaveTasksToFile(); break;
                case "8": exitTMS = true; break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    // ================= STUDENT GRADE SYSTEM =================
    static void RunStudentGradeManagementSystem()
    {
        bool exitGMS = false;

        while (!exitGMS)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n******************************");
            Console.WriteLine("  Student Grade Management System  ");
            Console.WriteLine("******************************");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Add Grade to Student");
            Console.WriteLine("4. Calculate Average Grade");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            Console.ResetColor();

            string choiceGMS = Console.ReadLine();

            switch (choiceGMS)
            {
                case "1": Student.AddStudent(); break;
                case "2": Student.ViewAllStudents(); break;
                case "3": Student.AddGradeToStudent(); break;
                case "4": Student.CalculateAverageForStudent(); break;
                case "5": exitGMS = true; break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    // ================= EXIT =================
    static void ExitSystem()
    {
        Console.WriteLine("Exiting the entire system. Goodbye!");
    }
}
