using System;
using System.Collections.Generic;
using System.Linq;
using BankSystem.Models;
using BankSystem.Utils;

namespace BankSystem.Services
{
    public static class ClientService
    {
        static List<Client> clients = new List<Client>();
        static int clientIdCounter = 1;

        public static void Initialize() => clients = FileService.LoadClients(ref clientIdCounter);

        public static void AddClient()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ДОБАВИТЬ КЛИЕНТА");
            ConsoleUI.DrawInfo("Введите '0' или 'отмена' для возврата в меню");

            string imya = Validator.ReadValidatedName("Имя");
            if (imya == null) return;

            string fam = Validator.ReadValidatedName("Фамилия");
            if (fam == null) return;

            string pas = Validator.ReadValidatedPassport();
            if (pas == null) return;

            string tel = Validator.ReadValidatedPhone();
            if (tel == null) return;

            Client c = new Client { Id = clientIdCounter++, Imya = imya, Familiya = fam, Pasport = pas, Telefon = tel, IsBlocked = false };
            clients.Add(c);
            ConsoleUI.DrawSuccess("Клиент успешно добавлен!");
            ConsoleUI.PressAnyKey();
        }

        public static void ShowClients()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("СПИСОК КЛИЕНТОВ");

            int[] w = { 4, 15, 12, 15, 15, 12 };
            string[] h = { "ID", "ФАМИЛИЯ", "ИМЯ", "ПАСПОРТ", "ТЕЛЕФОН", "СТАТУС" };

            // Верхняя рамка
            Console.ForegroundColor = ConsoleColor.DarkGray;
            string top = "┌";
            foreach (int width in w) top += new string('─', width + 2) + "┬";
            ConsoleUI.CenterPrint(top.TrimEnd('┬') + "┐");

            // Заголовок таблицы
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            string header = "│";
            for (int i = 0; i < h.Length; i++) header += h[i].PadRight(w[i] + 2) + "│";
            ConsoleUI.CenterPrint(header);
            Console.ResetColor();

            // Разделитель
            Console.ForegroundColor = ConsoleColor.DarkGray;
            string sep = "├";
            foreach (int width in w) sep += new string('─', width + 2) + "┼";
            ConsoleUI.CenterPrint(sep.TrimEnd('┼') + "┤");
            Console.ResetColor();

            // Данные
            foreach (var cl in clients)
            {
                string f = cl.Familiya.Length > w[1] ? cl.Familiya.Substring(0, w[1] - 3) + "..." : cl.Familiya;
                string im = cl.Imya.Length > w[2] ? cl.Imya.Substring(0, w[2] - 3) + "..." : cl.Imya;
                string p = cl.Pasport.Length > w[3] ? cl.Pasport.Substring(0, w[3] - 3) + "..." : cl.Pasport;
                string t = cl.Telefon.Length > w[4] ? cl.Telefon.Substring(0, w[4] - 3) + "..." : cl.Telefon;
                string s = cl.IsBlocked ? "ЗАБЛОКИРОВАН" : "активен";

                Console.ForegroundColor = cl.IsBlocked ? ConsoleColor.Red : ConsoleColor.Green;
                string row = $"│ {cl.Id.ToString().PadRight(w[0])} │ {f.PadRight(w[1])} │ {im.PadRight(w[2])} │ {p.PadRight(w[3])} │ {t.PadRight(w[4])} │ {s.PadRight(w[5])} │";
                ConsoleUI.CenterPrint(row);
            }

            // Нижняя рамка
            Console.ForegroundColor = ConsoleColor.DarkGray;
            string bottom = "└";
            foreach (int width in w) bottom += new string('─', width + 2) + "┴";
            ConsoleUI.CenterPrint(bottom.TrimEnd('┴') + "┘");
            Console.ResetColor();

            ConsoleUI.DrawInfo($"Всего клиентов: {clients.Count}");
            ConsoleUI.PressAnyKey();
        }

        public static void SearchClient()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("ПОИСК КЛИЕНТА");
            ConsoleUI.DrawInfo("1 - Фамилия | 2 - ID | 3 - Телефон | 0 - Отмена");
            string c = ConsoleUI.ReadCentered("Критерий: ");
            if (c == "0") return;

            List<Client> res = new List<Client>();
            if (c == "1") { string p = ConsoleUI.ReadCentered("Фамилия: ").ToLower(); if (p == "0") return; res = clients.Where(x => x.Familiya.ToLower().Contains(p)).ToList(); }
            else if (c == "2") { int id = Validator.ReadValidatedId("ID: "); if (id == -1) return; res = clients.Where(x => x.Id == id).ToList(); }
            else if (c == "3") { string t = ConsoleUI.ReadCentered("Телефон: "); if (t == "0") return; res = clients.Where(x => x.Telefon.Contains(t)).ToList(); }

            foreach (var cl in res) ConsoleUI.CenterPrint($"{cl.Id} | {cl.Familiya} {cl.Imya} | {cl.Telefon}", ConsoleColor.White);
            ConsoleUI.PressAnyKey();
        }

        public static void BlockClient()
        {
            int id = Validator.ReadValidatedId("ID клиента: ");
            if (id == -1) return;
            foreach (var cl in clients) if (cl.Id == id) { cl.IsBlocked = true; ConsoleUI.DrawSuccess("Клиент заблокирован"); break; }
            ConsoleUI.PressAnyKey();
        }

        public static void DeleteClient()
        {
            int id = Validator.ReadValidatedId("ID клиента: ");
            if (id == -1) return;
            if (AccountService.HasAccounts(id)) ConsoleUI.DrawError("Нельзя удалить клиента с активными счетами");
            else { clients.RemoveAll(x => x.Id == id); ConsoleUI.DrawSuccess("Клиент удалён"); }
            ConsoleUI.PressAnyKey();
        }

        public static void SortClients()
        {
            ConsoleUI.ClearScreen();
            ConsoleUI.DrawSubHeader("СОРТИРОВКА");
            ConsoleUI.DrawInfo("1 - Фамилия | 2 - ID | 0 - Отмена");
            string c = ConsoleUI.ReadCentered("Выбор: ");
            if (c == "0") return;
            var s = new List<Client>(clients);
            if (c == "1") s.Sort((a, b) => a.Familiya.CompareTo(b.Familiya));
            else if (c == "2") s.Sort((a, b) => a.Id.CompareTo(b.Id));
            foreach (var cl in s) ConsoleUI.CenterPrint($"{cl.Id} | {cl.Familiya} {cl.Imya}", ConsoleColor.White);
            ConsoleUI.PressAnyKey();
        }

        public static bool IsClientBlocked(int id) => clients.Any(x => x.Id == id && x.IsBlocked);
        public static void Save() => FileService.SaveClients(clients);
        public static int GetCount() => clients.Count;
        public static int GetBlockedCount() => clients.Count(x => x.IsBlocked);
        public static List<Client> GetAll() => clients;
    }
}