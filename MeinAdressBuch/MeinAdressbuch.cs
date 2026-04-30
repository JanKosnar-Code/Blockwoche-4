using MeinAdressBuch;

namespace MeinAdressBuch
{
    public class MeinAdressbuch()
    {
        public static void Main(string[] args)
        {
            Adressbuch meinAdressbuch = new Adressbuch();

            string UserListTxtPath = "UserList.txt";
            string PersonalData;
            string UserList;

            bool IdentityIsCorrect = false;

            string[] User;

            while (true) 
            {
                Console.WriteLine("Bitte Namen und Passwort mit Abstand getrennt Eingaben...");
                PersonalData = Console.ReadLine()!;
                if (PersonalData == null) Console.WriteLine("Falsche Eingabe!");
                else
                {
                    UserList = File.ReadAllText(UserListTxtPath);
                    User = UserList.Split("\r\n");

                    for (int i = 0; i < User.Length; i++)
                    {
                        if (PersonalData == User[i])
                        {
                            IdentityIsCorrect = true;
                            break;
                        }
                        else IdentityIsCorrect = false;
                    }

                    if (IdentityIsCorrect)
                    {
                        Console.WriteLine($"\nBenutzer Gefunden. Willkomen in MeinAdressbuch!\n");
                        meinAdressbuch.Start();
                        Console.WriteLine($"\nBis Später Benutzer, Danke für das Nutzen von MeinAdressbuch.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Benutzer Nicht Gefunden!");
                    }
                }
            }
        }
    }
}