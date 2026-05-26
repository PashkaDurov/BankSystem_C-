namespace BankSystem.Utils
{
    public static class MenuHelper
    {
        public static void ShowMainMenu()
        {
            ConsoleUI.ClearScreen();
            string[] items = { "1. Клиенты", "2. Счета", "3. Транзакции", "4. Чёрный список", "5. Статистика", "6. Сохранить и выйти" };
            ConsoleUI.DrawMenu(items, "ГЛАВНОЕ МЕНЮ");
        }

        public static void ShowClientMenu()
        {
            ConsoleUI.ClearScreen();
            string[] items = { "1. Добавить клиента", "2. Показать всех клиентов", "3. Поиск клиента", "4. Заблокировать клиента", "5. Удалить клиента", "6. Сортировка клиентов", "0. Назад" };
            ConsoleUI.DrawMenu(items, "МЕНЮ КЛИЕНТОВ");
        }

        public static void ShowAccountMenu()
        {
            ConsoleUI.ClearScreen();
            string[] items = { "1. Открыть счёт", "2. Показать все счета", "3. Пополнить счёт", "4. Снять со счёта", "5. Заблокировать счёт", "6. Поиск счёта", "7. Сортировка счетов", "0. Назад" };
            ConsoleUI.DrawMenu(items, "МЕНЮ СЧЕТОВ");
        }

        public static void ShowTransactionMenu()
        {
            ConsoleUI.ClearScreen();
            string[] items = { "1. Добавить транзакцию", "2. Показать историю", "3. Фильтр транзакций", "4. Сортировка транзакций", "0. Назад" };
            ConsoleUI.DrawMenu(items, "МЕНЮ ТРАНЗАКЦИЙ");
        }

        public static void ShowBlackListMenu()
        {
            ConsoleUI.ClearScreen();
            string[] items = { "1. Добавить в чёрный список", "2. Показать чёрный список", "3. Удалить из чёрного списка", "0. Назад" };
            ConsoleUI.DrawMenu(items, "ЧЁРНЫЙ СПИСОК");
        }
    }
}