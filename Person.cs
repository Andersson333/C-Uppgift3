using System;

namespace L0002B_uppgift3
{
    /// <summary>
    /// Klass som representerar en person med grundläggande information och personnummervalidering
    /// </summary>
    public class Person
    {
        // Egenskaper för personens grundläggande information
        public string Förnamn { get; set; }
        public string Efternamn { get; set; }
        public string Personnummer { get; set; }

        /// <summary>
        /// Kontrollerar om personnumret är giltigt enligt 21-algoritmen
        /// </summary>
        /// <returns>Sant om personnumret är giltigt, falskt annars</returns>
        public bool ValidatePersonnummer()
        {
            // Ta bort eventuella bindestreck och mellanslag
            string cleanNumber = Personnummer.Replace("-", "").Replace(" ", "");

            // Kontrollera att vi har exakt 10 siffror
            if (cleanNumber.Length != 10 || !long.TryParse(cleanNumber, out _))
                return false;

            // Beräkna kontrollsiffran enligt 21-algoritmen
            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                int digit = int.Parse(cleanNumber[i].ToString());
                if (i % 2 == 0)
                {
                    digit *= 2;
                    if (digit > 9)
                        digit = (digit % 10) + 1;
                }
                sum += digit;
            }

            // Jämför beräknad kontrollsiffra med den faktiska
            int checkDigit = int.Parse(cleanNumber[9].ToString());
            int calculatedCheck = (10 - (sum % 10)) % 10;

            return checkDigit == calculatedCheck;
        }

        /// <summary>
        /// Avgör personens kön baserat på näst sista siffran i personnumret
        /// </summary>
        /// <returns>Returnerar "Man" för udda tal och "Kvinna" för jämna tal</returns>
        public string GetGender()
        {
            // Ta bort eventuella bindestreck och mellanslag
            string cleanNumber = Personnummer.Replace("-", "").Replace(" ", "");
            if (cleanNumber.Length != 10)
                return "Ogiltigt personnummer";

            // Kontrollera näst sista siffran för att avgöra kön
            int genderDigit = int.Parse(cleanNumber[8].ToString());
            return genderDigit % 2 == 0 ? "Kvinna" : "Man";
        }
    }
} 