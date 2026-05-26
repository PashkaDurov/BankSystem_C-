using System;
using System.Text.RegularExpressions;

namespace BankSystem.Utils
{
    public static class Validator
    {
        private static bool CheckCancel(string input)
        {
            if (input.ToLower() == "0" || input.ToLower() == "отмена" || input.ToLower() == "назад")
            {
                ConsoleUI.DrawInfo("Действие отменено");
                ConsoleUI.PressAnyKey();
                return true;
            }
            return false;
        }

        public static string ReadValidatedName(string fieldName)
        {
            while (true)
            {
                string input = ConsoleUI.ReadCentered($"{fieldName}: ");
                if (CheckCancel(input)) return null;
                if (string.IsNullOrWhiteSpace(input)) { ConsoleUI.DrawError("Поле не может быть пустым"); continue; }
                if (Regex.IsMatch(input, @"\d")) { ConsoleUI.DrawError("Имя не должно содержать цифры"); continue; }
                return input;
            }
        }

        public static string ReadValidatedPhone()
        {
            while (true)
            {
                string input = ConsoleUI.ReadCentered("Телефон (только цифры и +): ");
                if (CheckCancel(input)) return null;
                if (string.IsNullOrWhiteSpace(input)) { ConsoleUI.DrawError("Телефон не может быть пустым"); continue; }
                if (!Regex.IsMatch(input, @"^[\d\+]+$")) { ConsoleUI.DrawError("Допускаются только цифры и символ +"); continue; }
                return input;
            }
        }

        public static string ReadValidatedPassport()
        {
            while (true)
            {
                string input = ConsoleUI.ReadCentered("Паспорт (серия и номер): ");
                if (CheckCancel(input)) return null;
                if (string.IsNullOrWhiteSpace(input)) { ConsoleUI.DrawError("Паспорт не может быть пустым"); continue; }
                if (!Regex.IsMatch(input, @"^[\d\s]+$")) { ConsoleUI.DrawError("Паспорт должен содержать только цифры"); continue; }
                return input;
            }
        }

        public static decimal ReadValidatedAmount(string prompt)
        {
            while (true)
            {
                string input = ConsoleUI.ReadCentered(prompt);
                if (CheckCancel(input)) return -1;
                if (decimal.TryParse(input, out decimal amount) && amount > 0) return amount;
                ConsoleUI.DrawError("Введите корректную положительную сумму");
            }
        }

        public static int ReadValidatedId(string prompt)
        {
            while (true)
            {
                string input = ConsoleUI.ReadCentered(prompt);
                if (CheckCancel(input)) return -1;
                if (int.TryParse(input, out int id) && id > 0) return id;
                ConsoleUI.DrawError("Введите корректный положительный ID");
            }
        }
    }
}