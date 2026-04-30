using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace MeinAdressBuch
{
    // Hier sind (Fast) Alle wichtigen Funktionen Drinnen
    internal class Personen
    {
        private List<Person> personen; 

        public Personen()
        {
            personen = new List<Person>();
        }

        public void SaveChanges()
        {
            string Path;
            string BackToTxt = string.Empty;

            int count = 1;

            foreach (Person p in personen)
            {
                if (count == 1) BackToTxt = p.Vorname + ";";
                else BackToTxt = BackToTxt + p.Vorname + ";";

                BackToTxt = BackToTxt + p.Nachname + ";";
                BackToTxt = BackToTxt + p.Geburtsdatum + ";";
                BackToTxt = BackToTxt + p.Adresse + ";";
                BackToTxt = BackToTxt + p.Postleitzahl + ";";

                if (count == personen.Count) BackToTxt = BackToTxt + p.Telefonnummer;
                else BackToTxt = BackToTxt + p.Telefonnummer + "\n";

                count++;
            }
            Console.WriteLine("\nEinen Path Für die File: ");
            Path = Console.ReadLine()!;
            if (Path == null) { Console.WriteLine("\nFalsche Eingabe!"); return; }
            BackToTxt = Base64Encode(BackToTxt);
            File.WriteAllText(Path, BackToTxt);

            Console.WriteLine("\nSpeichern Erfolgreich...\n");
        }

        public void AllPersons()
        {
            Console.WriteLine("\n");
            foreach (Person p in personen)
            {
                Console.WriteLine($"{p.Vorname} {p.Nachname} {p.Geburtsdatum} {p.Adresse} {p.Postleitzahl} {p.Telefonnummer}");
            }
        }

        public void PersonSearch()
        {
            string Input = string.Empty;
            int Count = 1;

            Console.WriteLine("\nGib einen Begriff in einem Kontakt ein (z.B. Ein Geburtsdatum oder einen Namen) um nach Kontakten die Übereinstimmen zu suchen: ");
            Input = Console.ReadLine()!; Console.WriteLine("\n");
            if (Input == null) { Console.WriteLine("Falsche Eingabe!"); return; }

            foreach (Person p in personen)
            {
                bool Übereinstimung = false;

                if (p.Vorname == Input) Übereinstimung = true;
                else if (p.Nachname == Input) Übereinstimung = true;
                else if (p.Geburtsdatum == Input) Übereinstimung = true;
                else if (p.Adresse == Input) Übereinstimung = true;
                else if (p.Postleitzahl == Input) Übereinstimung = true;
                else if (p.Telefonnummer == Input) Übereinstimung = true;
                else Console.WriteLine($"Keine Übereinstimmung Gefunden bei person {Count}");

                if (Übereinstimung)
                {
                    Console.WriteLine($"Person {Count}: {p.Vorname} {p.Nachname} {p.Geburtsdatum} {p.Adresse} {p.Postleitzahl} {p.Telefonnummer}");
                }

                Count++;
            }
        }

        public void AddPerson()
        {
            bool ValidAnswer = true;
            string Input;
            string[] Text;
            Person p = new Person();

            Console.WriteLine("\nSchreibe Vornamen, Nachnamen, Geburtsdatum, Adresse, Postleitzahl und Telefonnummer der Person die du Hinzufügen willst mit Beistrich Abstand (, ) Auf: \n");
            Input = Console.ReadLine()!;
            if (Input == null) { Console.WriteLine("Falsche Eingabe!"); return; }
            ValidAnswer = Pruefen(Input);

            if (ValidAnswer == true)
            {
                Text = Input.Split(", ");

                p.Vorname = Text[0];
                p.Nachname = Text[1];
                p.Geburtsdatum = Text[2];
                p.Adresse = Text[3];
                p.Postleitzahl = Text[4];
                p.Telefonnummer = Text[5];

                personen.Add(p);

                Console.WriteLine("\nPerson Erfolgreich Hinzugefügt!");
            }
            else Console.WriteLine("\nFalsche Eingabe!");
        }

        public void RemovePerson()
        {
            string Input = string.Empty;

            int DelInput;
            int Count = 1;
            int InterCount = 0;

            Console.WriteLine("\nSuche nach eien Namen oder Nachnamen um Übereinstimmende Datensätze zu finden: ");
            Input = Console.ReadLine()!; Console.WriteLine("\n");
            if (Input == null) { Console.WriteLine("\nFalsche Eingabe!"); return; }

            foreach (Person p in personen)
            {
                bool FoundMatch = false;

                if (p.Vorname == Input) FoundMatch = true;
                else if (p.Nachname == Input) FoundMatch = true;
                else Console.WriteLine($"Keine Personen im Datensatz {Count} Gefunden");

                if (FoundMatch)
                {
                    Console.WriteLine($"{p.Vorname} {p.Nachname} {p.Geburtsdatum} {p.Adresse} {p.Postleitzahl} {p.Telefonnummer}");
                    InterCount++;
                }

                Count++;
            }

            if (InterCount == 0) { Console.WriteLine("\nKeine Personen mit diesen Angaben Gefunden."); return; }

            Console.WriteLine("\nWelchen der Datensätze willst du Löschen?\n");
            try
            {
                DelInput = Convert.ToInt32(Console.ReadLine());
                personen.RemoveAt(DelInput - 1);

                Console.WriteLine("\nLöschen Erfolgrsich1");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Falsche Eingabe!");
            }
        }

        public int GetPersonenCount()
        {
            return personen.Count;
        }

        public bool Pruefen(string Input)
        {
            string[] Text;
            bool CheckNumber;

            DateTime ValidDate;

            Text = Input.Split(", ");

            CheckNumber = double.TryParse(Text[0], out double Temp1);
            if (CheckNumber == false) CheckNumber = double.TryParse(Text[1], out double Temp2);

            if (Text.Length == 6 && CheckNumber == false && DateTime.TryParse(Text[2], out ValidDate)) return true;
            else return false;
        }

        public static string Base64Encode(string Text)
        {
            var OutputText = System.Text.Encoding.UTF8.GetBytes(Text);
            return System.Convert.ToBase64String(OutputText);
        }

        public List<Person> GetPersonen(string[] D)
        {
            string[] Result = new string[6];
            foreach (string item in D)
            {
                Result = item.Split(';');

                Person p = new Person();
                p.Vorname = Result[0];
                p.Nachname = Result[1];
                p.Geburtsdatum = Result[2];
                p.Adresse = Result[3];
                p.Postleitzahl = Result[4];
                p.Telefonnummer = Result[5];

                personen.Add(p);
            }
            return personen;
        }
    }
}
