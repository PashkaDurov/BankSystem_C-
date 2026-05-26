using System;
using System.Collections.Generic;
using System.Linq;
using BankSystem.Models;
using BankSystem.Utils;

namespace BankSystem.Services
{
    public static class TransactionService
    {
        static List<Transaction> transactions = new List<Transaction>();
        static int transactionIdCounter = 1;

        public static void Initialize() => transactions = FileService.LoadTransactions(ref transactionIdCounter);

        public static void AddTransaction()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("НОВАЯ ТРАНЗАКЦИЯ");
            ConsoleUI.DrawInfo("Введите '0' для отмены");

            int accountId = Validator.ReadValidatedId("ID счёта: ");
            if (accountId == -1) return;

            string tip = ConsoleUI.ReadCentered("Тип (income/expense): ").ToLower();
            if (tip == "0") return;

            decimal summa = Validator.ReadValidatedAmount("Сумма: ");
            if (summa == -1) return;

            string opisanie = ConsoleUI.ReadCentered("Описание: ");
            if (opisanie == "0") return;

            transactions.Add(new Transaction { TransactionId = transactionIdCounter++, AccountId = accountId, Tip = tip, Summa = summa, Data = DateTime.Now, Opisanie = opisanie });
            ConsoleUI.DrawSuccess("Транзакция добавлена!");
            ConsoleUI.PressAnyKey();
        }

        public static void ShowTransactions()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ИСТОРИЯ ТРАНЗАКЦИЙ");

            int[] w = { 6, 10, 10, 12, 12, 20 };
            string[] h = { "ID", "ID СЧЁТА", "ТИП", "СУММА", "ДАТА", "ОПИСАНИЕ" };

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

            foreach (var tr in transactions)
            {
                string t = tr.Tip == "income" ? "доход" : "расход";
                Console.ForegroundColor = tr.Tip == "income" ? ConsoleColor.Green : ConsoleColor.Red;
                string desc = tr.Opisanie.Length > w[5] ? tr.Opisanie.Substring(0, w[5] - 3) + "..." : tr.Opisanie;
                string row = $"│ {tr.TransactionId.ToString().PadRight(w[0])} │ {tr.AccountId.ToString().PadRight(w[1])} │ {t.PadRight(w[2])} │ {tr.Summa.ToString("F2").PadRight(w[3])} │ {tr.Data.ToString("dd.MM.yyyy").PadRight(w[4])} │ {desc.PadRight(w[5])} │";
                ConsoleUI.CenterPrint(row);
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            string bottom = "└";
            foreach (int width in w) bottom += new string('─', width + 2) + "┴";
            ConsoleUI.CenterPrint(bottom.TrimEnd('┴') + "┘");
            Console.ResetColor();

            ConsoleUI.PressAnyKey();
        }

        public static void FilterTransactions()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ФИЛЬТР ТРАНЗАКЦИЙ");
            ConsoleUI.DrawInfo("1 - Дата | 2 - Тип | 3 - Сумма | 0 - Отмена");
            string c = ConsoleUI.ReadCentered("Критерий: ");
            if (c == "0") return;

            List<Transaction> res = new List<Transaction>();
            if (c == "1") { ConsoleUI.DrawInfo("Формат: dd.MM.yyyy"); string d = ConsoleUI.ReadCentered("Дата: "); if (d == "0") return; if (DateTime.TryParse(d, out DateTime dt)) res = transactions.Where(t => t.Data.Date == dt.Date).ToList(); }
            else if (c == "2") { string t = ConsoleUI.ReadCentered("Тип (income/expense): ").ToLower(); if (t == "0") return; res = transactions.Where(tr => tr.Tip == t).ToList(); }
            else if (c == "3") { decimal m = Validator.ReadValidatedAmount("Мин. сумма: "); if (m == -1) return; res = transactions.Where(tr => tr.Summa >= m).ToList(); }

            foreach (var tr in res) ConsoleUI.CenterPrint($"{tr.TransactionId} | {tr.Tip} | {tr.Summa} | {tr.Data:dd.MM.yyyy}", ConsoleColor.White);
            ConsoleUI.PressAnyKey();
        }

        public static void SortTransactions()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("СОРТИРОВКА ТРАНЗАКЦИЙ");
            ConsoleUI.DrawInfo("1 - Дата | 2 - Сумма | 0 - Отмена");
            string c = ConsoleUI.ReadCentered("Выбор: ");
            if (c == "0") return;

            var s = new List<Transaction>(transactions);
            if (c == "1") s.Sort((a, b) => a.Data.CompareTo(b.Data));
            else if (c == "2") s.Sort((a, b) => a.Summa.CompareTo(b.Summa));

            foreach (var tr in s) ConsoleUI.CenterPrint($"{tr.TransactionId} | {tr.Summa} | {tr.Data:dd.MM.yyyy}", ConsoleColor.White);
            ConsoleUI.PressAnyKey();
        }

        public static void Save() => FileService.SaveTransactions(transactions);
        public static int GetCount() => transactions.Count;
        public static List<Transaction> GetAll() => transactions;
    }
}