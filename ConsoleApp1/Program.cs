using System;
using System.Linq;
using BankSystem.Services;
using BankSystem.Utils;
using BankSystem.Models;

namespace BankSystem
{
    class Program
    {
        static void Main()
        {
            FileService.CreateDataDirectory();
            ClientService.Initialize();
            AccountService.Initialize();
            TransactionService.Initialize();
            BlackListService.Initialize();

            while (true)
            {
                MenuHelper.ShowMainMenu();
                string choice = Console.ReadLine();
                if (choice == "1") ClientMenu();
                else if (choice == "2") AccountMenu();
                else if (choice == "3") TransactionMenu();
                else if (choice == "4") BlackListMenu();
                else if (choice == "5") ShowStats();
                else if (choice == "6") { SaveAllData(); break; }
            }
        }

        static void ClientMenu()
        {
            while (true)
            {
                MenuHelper.ShowClientMenu();
                string choice = Console.ReadLine();
                if (choice == "1") ClientService.AddClient();
                else if (choice == "2") ClientService.ShowClients();
                else if (choice == "3") ClientService.SearchClient();
                else if (choice == "4") ClientService.BlockClient();
                else if (choice == "5") ClientService.DeleteClient();
                else if (choice == "6") ClientService.SortClients();
                else if (choice == "7") break;
            }
        }

        static void AccountMenu()
        {
            while (true)
            {
                MenuHelper.ShowAccountMenu();
                string choice = Console.ReadLine();
                if (choice == "1") AccountService.OpenAccount();
                else if (choice == "2") AccountService.ShowAccounts();
                else if (choice == "3") AccountService.Deposit();
                else if (choice == "4") AccountService.Withdraw();
                else if (choice == "5") AccountService.BlockAccount();
                else if (choice == "6") AccountService.SearchAccount();
                else if (choice == "7") AccountService.SortAccounts();
                else if (choice == "8") break;
            }
        }

        static void TransactionMenu()
        {
            while (true)
            {
                MenuHelper.ShowTransactionMenu();
                string choice = Console.ReadLine();
                if (choice == "1") TransactionService.AddTransaction();
                else if (choice == "2") TransactionService.ShowTransactions();
                else if (choice == "3") TransactionService.FilterTransactions();
                else if (choice == "4") TransactionService.SortTransactions();
                else if (choice == "5") break;
            }
        }

        static void BlackListMenu()
        {
            while (true)
            {
                MenuHelper.ShowBlackListMenu();
                string choice = Console.ReadLine();
                if (choice == "1") BlackListService.AddToBlackList();
                else if (choice == "2") BlackListService.ShowBlackList();
                else if (choice == "3") BlackListService.RemoveFromBlackList();
                else if (choice == "4") break;
            }
        }

        static void ShowStats()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("СТАТИСТИКА БАНКА");
            int totalClients = ClientService.GetCount();
            int blockedClients = ClientService.GetBlockedCount();
            int totalAccounts = AccountService.GetCount();
            int totalTransactions = TransactionService.GetCount();
            decimal totalBalance = AccountService.GetTotalBalance();
            decimal avgBalance = AccountService.GetAverageBalance();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  ОБЩАЯ ИНФОРМАЦИЯ:");
            Console.WriteLine("  " + new string('─', 35));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  │ Всего клиентов: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"{totalClients}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  │ Заблокировано: ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{blockedClients}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  │ Всего счетов: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"{totalAccounts}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  │ Всего транзакций: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"{totalTransactions}");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  ФИНАНСОВАЯ ИНФОРМАЦИЯ:");
            Console.WriteLine("  " + new string('─', 35));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  │ Общий баланс: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{totalBalance:F2} ₽");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  │ Средний баланс: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{avgBalance:F2} ₽");
            var clients = ClientService.GetAll();
            var accounts = AccountService.GetAll();
            var richestClient = clients.OrderByDescending(c => accounts.Where(a => a.ClientId == c.Id).Sum(a => a.Balance)).FirstOrDefault();
            if (richestClient != null && richestClient.Id != 0)
            {
                decimal clientBalance = accounts.Where(a => a.ClientId == richestClient.Id).Sum(a => a.Balance);
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("  САМЫЙ БОГАТЫЙ КЛИЕНТ:");
                Console.WriteLine("  " + new string('─', 35));
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"  │ {richestClient.Familiya} {richestClient.Imya}");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"  │ Баланс: {clientBalance:F2} ₽");
            }
            Console.ResetColor();
            Console.WriteLine();
            ConsoleUI.PressAnyKey();
        }

        static void SaveAllData()
        {
            ClientService.Save();
            AccountService.Save();
            TransactionService.Save();
            BlackListService.Save();
            ConsoleUI.DrawSuccess("Данные сохранены!");
            ConsoleUI.PressAnyKey();
        }
    }
}