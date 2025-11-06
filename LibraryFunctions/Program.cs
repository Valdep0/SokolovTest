using LibraryLib; // Подключаем нашу библиотеку
class Program
{
    static void Main()
    {
        //объект библиотеки для тестирования
        LibraryFunctions library = new LibraryFunctions();
        //метод получения названия библиотеки
        Console.WriteLine("Название библиотеки: " + library.GetLibraryName());
        //метод получения главного библиотекаря
        Console.WriteLine("Главный библиотекарь: " + library.GetChiefLibrarian());
        //генерациz кода книги
        Console.WriteLine("Код книги: " + library.GenerateBookCode("FIC", 123));
        //изменение главного библиотекаря
        bool success = library.SetChiefLibrarian("Петров П.С.");
        Console.WriteLine("Изменение главного: " + (success ? "Успешно" : "Не удалось"));
        //получение списка сотрудников
        Console.WriteLine("\nСписок сотрудников:");
        foreach (var employee in library.GetStaff())
        {
            Console.WriteLine(" - " + employee);
        }
        //добавление сотрудника
        library.AddStaff("Новый С.И.");
        Console.WriteLine("\nПосле добавления сотрудника:");
        foreach (var employee in library.GetStaff())
        {
            Console.WriteLine(" - " + employee);
        }
    }
}