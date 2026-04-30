using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeinAdressBuch
{
    // Klasse zum erstellen der Personen
    internal class Person
    {
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string Geburtsdatum { get; set; }
        public string Adresse { get; set; }
        public string Postleitzahl { get; set; }
        public string Telefonnummer { get; set; }

        public Person()
        {
            Vorname = String.Empty;
            Nachname = String.Empty;
            Geburtsdatum = String.Empty;
            Adresse = String.Empty;
            Postleitzahl = String.Empty;
            Telefonnummer = String.Empty;
        }
    }
}
