using System.Diagnostics;
using System.Runtime.InteropServices;

namespace NotesApp
{
    internal class Program
    {
        static List<string> notes = new List<string>();
        static void Main(string[] args)
        {
            Console.WriteLine("Приложение заметок.");
            Console.WriteLine("1. Добавить заметку");
            Console.WriteLine("0. Выход(нажмите дважды Enter)");
            Console.Write("Выбрать действие: ");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                AddNote();
            }
            else if (choice == "0")
            {
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
            }
        }
        static void AddNote()
        {
            Console.Write("Введите запрос: ");
            string note = Console.ReadLine();
            if (note != "")
            {
                notes.Add(note);
                Console.WriteLine("Заметка добавлена");
            }
            else
            {
                Console.WriteLine("Заметка пустая!!!");
            }
        }
    }
}
