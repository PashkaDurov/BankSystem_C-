using System;
using System.Collections.Generic;
using BankSystem.Models;
using BankSystem.Utils;

namespace BankSystem.Services
{
    public static class BlackListService
    {
        static List<BlackListRecord> blackList = new List<BlackListRecord>();
        static int blackListIdCounter = 1;

        public static void Initialize() => blackList = FileService.LoadBlackList(ref blackListIdCounter);

        public static void AddToBlackList()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ДОБАВИТЬ В ЧЁРНЫЙ СПИСОК");
            ConsoleUI.DrawInfo("Введите '0' для отмены");

            int clientId = Validator.ReadValidatedId("ID клиента: ");
            if (clientId == -1) return;

            string prichina = ConsoleUI.ReadCentered("Причина: ");
            if (prichina == "0") return;

            blackList.Add(new BlackListRecord { RecordId = blackListIdCounter++, ClientId = clientId, Prichina = prichina, DataBlokirovki = DateTime.Now });
            ConsoleUI.DrawSuccess("Клиент добавлен в чёрный список!");
            ConsoleUI.PressAnyKey();
        }

        public static void ShowBlackList()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ЧЁРНЫЙ СПИСОК");

            int[] w = { 10, 12, 25, 12 };
            string[] h = { "ID ЗАПИСИ", "ID КЛИЕНТА", "ПРИЧИНА", "ДАТА" };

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

            foreach (var rec in blackList)
            {
                string reason = rec.Prichina.Length > w[2] ? rec.Prichina.Substring(0, w[2] - 3) + "..." : rec.Prichina;
                Console.ForegroundColor = ConsoleColor.White;
                string row = $"│ {rec.RecordId.ToString().PadRight(w[0])} │ {rec.ClientId.ToString().PadRight(w[1])} │ {reason.PadRight(w[2])} │ {rec.DataBlokirovki.ToString("dd.MM.yyyy").PadRight(w[3])} │";
                ConsoleUI.CenterPrint(row);
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            string bottom = "└";
            foreach (int width in w) bottom += new string('─', width + 2) + "┴";
            ConsoleUI.CenterPrint(bottom.TrimEnd('┴') + "┘");
            Console.ResetColor();

            ConsoleUI.PressAnyKey();
        }

        public static void RemoveFromBlackList()
        {
            int id = Validator.ReadValidatedId("ID записи: ");
            if (id == -1) return;

            blackList.RemoveAll(r => r.RecordId == id);
            ConsoleUI.DrawSuccess("Запись удалена!");
            ConsoleUI.PressAnyKey();
        }

        public static void Save() => FileService.SaveBlackList(blackList);
        public static int GetCount() => blackList.Count;
    }
}