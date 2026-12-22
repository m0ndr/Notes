using System.ComponentModel.Design;
﻿using System.Diagnostics;
using System.Runtime.InteropServices;

namespace NotesApp
{
    internal class Program
    {
        static List<string> notes = new List<string>();
        static void Main(string[] args)
        {
            Console.WriteLine("Приложение заметок.");
            Console.WriteLine("1. Ошибка");
            Console.WriteLine("2. Показать заметки");
            Console.WriteLine("3. Удалить заметку");
            Console.WriteLine("4. Найти заметку");
            Console.WriteLine("0. Выход(нажмите дважды Enter)");
            Console.Write("Выбрать действие: ");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                AddNote();
            }
            else if (choice == "2")
            {
                ShowNotes();
            }
            else if (choice == "4")
            {
                SearchNote();
            }
            else if (choice == "3")
            {
                DeleteNote();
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
        static void SearchNote()
        {
            Console.Write("Введите слово для поиска: ");
            string search = Console.ReadLine();
            bool found = false;
            for (int i = 0; i < notes.Count; i++)
            {
                if (notes[i].Contains(search))
                {
                    Console.WriteLine((i + 1) + ". " + notes[i]);
                    found = true;
                }
            }
            if (found == false)
            {
                Console.WriteLine("Заметки не найдены");
            }
        }
        static void DeleteNote()
        {
            if (notes.Count == 0)
            {
                Console.WriteLine("Список заметок пуст!");
            }
            else
            {
                ShowNotes();
                Console.Write("Введите номер заметки: ");
                int number = Convert.ToInt32(Console.ReadLine());
                if (number > 0 && number <= notes.Count)
                {
                    notes.RemoveAt(number - 1);
                    Console.WriteLine("Заметка удалена!");
                }
                else
                {
                    Console.WriteLine("Такой заметки нет!");
                }
            }
        }
    }
}
