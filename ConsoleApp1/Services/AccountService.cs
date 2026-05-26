using System;
using System.Collections.Generic;
using System.Linq;
using BankSystem.Models;
using BankSystem.Utils;

namespace BankSystem.Services
{
    public static class AccountService
    {
        static List<BankAccount> accounts = new List<BankAccount>();
        static int accountIdCounter = 1;

        public static void Initialize() => accounts = FileService.LoadAccounts(ref accountIdCounter);

        public static void OpenAccount()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ОТКРЫТЬ СЧЁТ");
            ConsoleUI.DrawInfo("Введите '0' для отмены");

            int clientId = Validator.ReadValidatedId("ID клиента: ");
            if (clientId == -1) return;

            if (ClientService.IsClientBlocked(clientId))
            {
                ConsoleUI.DrawError("Нельзя открыть счёт заблокированному клиенту");
                ConsoleUI.PressAnyKey();
                return;
            }

            ConsoleUI.DrawInfo("Валюта: RUB, USD, EUR");
            string valuta = ConsoleUI.ReadCentered("Валюта: ").ToUpper();
            if (valuta == "0") return;

            accounts.Add(new BankAccount { AccountId = accountIdCounter++, ClientId = clientId, Balance = 0, Valuta = valuta, IsBlocked = false });
            ConsoleUI.DrawSuccess("Счёт успешно открыт!");
            ConsoleUI.PressAnyKey();
        }

        public static void ShowAccounts()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("БАНКОВСКИЕ СЧЕТА");

            int[] w = { 10, 10, 15, 8, 15 };
            string[] h = { "ID СЧЁТА", "ID КЛИЕНТА", "БАЛАНС", "ВАЛЮТА", "СТАТУС" };

            Console.ForegroundColor = ConsoleColor.DarkGray;
            string top = "┌";
            foreach (int width in w) top += new string('─', width + 2) + "┬";
            ConsoleUI.CenterPrint(top.TrimEnd('┬') + "┐");

            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            string header = "│";
            for (int i = 0; i < h.Length; i++) header += h[i].PadRight(w[i] + 2) + "│";
            ConsoleUI.CenterPrint(header);
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            string sep = "├";
            foreach (int width in w) sep += new string('─', width + 2) + "┼";
            ConsoleUI.CenterPrint(sep.TrimEnd('┼') + "┤");
            Console.ResetColor();

            foreach (var acc in accounts)
            {
                string s = acc.IsBlocked ? "ЗАБЛОКИРОВАН" : "активен";
                Console.ForegroundColor = acc.IsBlocked ? ConsoleColor.Red : ConsoleColor.Green;
                string row = $"│ {acc.AccountId.ToString().PadRight(w[0])} │ {acc.ClientId.ToString().PadRight(w[1])} │ {acc.Balance.ToString("F2").PadRight(w[2])} │ {acc.Valuta.PadRight(w[3])} │ {s.PadRight(w[4])} │";
                ConsoleUI.CenterPrint(row);
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            string bottom = "└";
            foreach (int width in w) bottom += new string('─', width + 2) + "┴";
            ConsoleUI.CenterPrint(bottom.TrimEnd('┴') + "┘");
            Console.ResetColor();

            decimal total = accounts.Sum(a => a.Balance);
            ConsoleUI.DrawInfo($"Общий баланс: {total:F2}");
            ConsoleUI.PressAnyKey();
        }

        public static void Deposit()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ПОПОЛНЕНИЕ СЧЁТА");
            ConsoleUI.DrawInfo("Введите '0' для отмены");

            int accountId = Validator.ReadValidatedId("ID счёта: ");
            if (accountId == -1) return;

            var acc = accounts.FirstOrDefault(a => a.AccountId == accountId);
            if (acc.AccountId == 0) { ConsoleUI.DrawError("Счёт не найден"); ConsoleUI.PressAnyKey(); return; }
            if (acc.IsBlocked) { ConsoleUI.DrawError("Счёт заблокирован"); ConsoleUI.PressAnyKey(); return; }

            decimal summa = Validator.ReadValidatedAmount("Сумма пополнения: ");
            if (summa == -1) return;

            acc.Balance += summa;
            int idx = accounts.IndexOf(acc);
            accounts[idx] = acc;

            ConsoleUI.DrawSuccess($"Счёт пополнен на {summa}");
            ConsoleUI.PressAnyKey();
        }

        public static void Withdraw()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("СНЯТИЕ СО СЧЁТА");
            ConsoleUI.DrawInfo("Введите '0' для отмены");

            int accountId = Validator.ReadValidatedId("ID счёта: ");
            if (accountId == -1) return;

            var acc = accounts.FirstOrDefault(a => a.AccountId == accountId);
            if (acc.AccountId == 0) { ConsoleUI.DrawError("Счёт не найден"); ConsoleUI.PressAnyKey(); return; }
            if (acc.IsBlocked) { ConsoleUI.DrawError("Счёт заблокирован"); ConsoleUI.PressAnyKey(); return; }

            decimal summa = Validator.ReadValidatedAmount("Сумма снятия: ");
            if (summa == -1) return;

            if (acc.Balance < summa) { ConsoleUI.DrawError("Недостаточно средств"); ConsoleUI.PressAnyKey(); return; }

            acc.Balance -= summa;
            int idx = accounts.IndexOf(acc);
            accounts[idx] = acc;

            ConsoleUI.DrawSuccess($"Снято {summa}");
            ConsoleUI.PressAnyKey();
        }

        public static void BlockAccount()
        {
            int accountId = Validator.ReadValidatedId("ID счёта: ");
            if (accountId == -1) return;

            for (int i = 0; i < accounts.Count; i++)
            {
                if (accounts[i].AccountId == accountId)
                {
                    var acc = accounts[i];
                    acc.IsBlocked = true;
                    accounts[i] = acc;
                    ConsoleUI.DrawSuccess("Счёт заблокирован");
                    break;
                }
            }
            ConsoleUI.PressAnyKey();
        }

        public static void SearchAccount()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ПОИСК СЧЁТА");
            ConsoleUI.DrawInfo("1 - ID клиента | 2 - Валюта | 3 - Статус | 0 - Отмена");
            string c = ConsoleUI.ReadCentered("Критерий: ");
            if (c == "0") return;

            List<BankAccount> res = new List<BankAccount>();
            if (c == "1") { int cid = Validator.ReadValidatedId("ID клиента: "); if (cid == -1) return; res = accounts.Where(a => a.ClientId == cid).ToList(); }
            else if (c == "2") { string v = ConsoleUI.ReadCentered("Валюта: ").ToUpper(); if (v == "0") return; res = accounts.Where(a => a.Valuta == v).ToList(); }
            else if (c == "3") { string s = ConsoleUI.ReadCentered("Статус (blocked/active): "); if (s == "0") return; bool b = s.ToLower() == "blocked"; res = accounts.Where(a => a.IsBlocked == b).ToList(); }

            foreach (var acc in res) ConsoleUI.CenterPrint($"{acc.AccountId} | {acc.ClientId} | {acc.Balance} {acc.Valuta}", ConsoleColor.White);
            ConsoleUI.PressAnyKey();
        }

        public static void SortAccounts()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("СОРТИРОВКА СЧЕТОВ");
            ConsoleUI.DrawInfo("1 - Баланс | 2 - Валюта | 0 - Отмена");
            string c = ConsoleUI.ReadCentered("Выбор: ");
            if (c == "0") return;

            var s = new List<BankAccount>(accounts);
            if (c == "1") s.Sort((a, b) => a.Balance.CompareTo(b.Balance));
            else if (c == "2") s.Sort((a, b) => a.Valuta.CompareTo(b.Valuta));

            foreach (var acc in s) ConsoleUI.CenterPrint($"{acc.AccountId} | {acc.Balance} {acc.Valuta}", ConsoleColor.White);
            ConsoleUI.PressAnyKey();
        }

        public static bool HasAccounts(int clientId) => accounts.Any(a => a.ClientId == clientId);
        public static void Save() => FileService.SaveAccounts(accounts);
        public static int GetCount() => accounts.Count;
        public static decimal GetTotalBalance() => accounts.Sum(a => a.Balance);
        public static decimal GetAverageBalance() => accounts.Count > 0 ? accounts.Average(a => a.Balance) : 0;
        public static List<BankAccount> GetAll() => accounts;
    }
}