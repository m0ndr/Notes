using System.ComponentModel.Design;

namespace NotesApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Приложение заметок.");
            Console.WriteLine("2. Показать заметки");
            else if (choise == "2")
            {
                ShowNotes();
            }
        }
        static void ShowNotes()
        {
            if (notes.Count == 0)
            {
                Console.WriteLine("Список заметок пуст!");
            }
            else
            {
                Console.WriteLine("Список заметок:");
                for (int i = 0; i < notes.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + notes[i]);
                }
            }

        }
    }
}
