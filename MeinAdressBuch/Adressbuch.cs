using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MeinAdressBuch;

namespace MeinAdressBuch
{
    internal class Adressbuch
    {
        private Personen personen;
        
        public void Start()
        {
            string[] FileContent;

            string? FilePath = string.Empty;
            string? FileInput = string.Empty;
            string? Input = string.Empty;

            int PersonenCount;

            bool Loop = true;

            while (true)
            {
                Console.WriteLine("Dateipfad zur Kontakte Datei eingeben...\n");
                FilePath = Console.ReadLine();

                if (FilePath == null) Console.WriteLine($"\n\nFalsche Eingabe!\n\n");
                else
                {
                    if (!File.Exists(FilePath))
                        Console.WriteLine("\n\nFile Exestiert nicht!\n\n");
                    else
                    {
                        FileInput = File.ReadAllText(FilePath);
                        FileInput = Base64Decode(FileInput);
                        FileContent = FileInput.Split('\n');
                        break;
                    }
                }
            }
            personen = new Personen();
            personen.GetPersonen(FileContent);

            while(Loop)
            {
                PersonenCount = personen.GetPersonenCount();

                Console.WriteLine($"\nIn Dieser Kontakte Liste exestieren {PersonenCount} Personen");
                Console.WriteLine("Was Willst du machen?: ");
                Console.WriteLine("H: Ein Kontakt Hinzugügen");
                Console.WriteLine("S: Einen Kontakt Suchen");
                Console.WriteLine("A: Alle Kontakte Auflisten");
                Console.WriteLine("L: Einen Kontakt Löschen");
                Console.WriteLine("X: Alle Änderungen Speichern");
                Console.WriteLine("C: Programm Beenden\n");
                Input = Console.ReadLine()!.ToLower();
                if (Input == null) Console.WriteLine("Falsche Eingabe!");
                else
                {
                    switch (Input)
                    {
                        case "h":
                            personen.AddPerson();
                            break;
                        case "s":
                            personen.PersonSearch();
                            break;
                        case "a":
                            personen.AllPersons();
                            break;
                        case "l":
                            personen.RemovePerson();
                            break;
                        case "x":
                            personen.SaveChanges();
                            break;
                        case "c":
                            Console.WriteLine("\nAlle Änderungen Speichern? (Ja/Nein) \n");
                            Input = Console.ReadLine()!.ToLower();
                            if (Input == "ja") { personen.SaveChanges(); Loop = false; }
                            else if (Input == "nein") Loop = false;
                            else Console.WriteLine("\nFalsche Eingabe!");
                            break;
                        default:
                            Console.WriteLine("Falsche Eingabe");
                            break;
                    }
                }
            }
        }
        public static string Base64Decode(string Text)
        {
            var OutputText = System.Convert.FromBase64String(Text);
            return System.Text.Encoding.UTF8.GetString(OutputText);
        }
    }
}