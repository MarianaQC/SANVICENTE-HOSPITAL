using System;

namespace HospitalManagementSystem.Utils
{
    // Helper class to check what the user types
    public static class InputValidator
    {
        // Make sure the user does not leave the field empty
        public static string ReadRequiredString(string prompt)
        {
            string value;
            do
            {
                Console.Write(prompt);
                value = Console.ReadLine().Trim();
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("  ❌ This field cannot be empty. Try again.");
                }
            }
            while (string.IsNullOrEmpty(value));

            return value;
        }

        // Ask for a number and check it really is a number
        public static int ReadRequiredInt(string prompt)
        {
            int number;
            string text;
            bool isValid;

            do
            {
                Console.Write(prompt);
                text = Console.ReadLine().Trim();
                isValid = int.TryParse(text, out number);

                if (!isValid)
                {
                    Console.WriteLine("  ❌ Please type a valid whole number.");
                }
            }
            while (!isValid);

            return number;
        }

        // Ask for a date and time in a simple format
        public static DateTime ReadRequiredDateTime(string prompt)
        {
            DateTime dateValue;
            string text;
            bool isValid;

            do
            {
                Console.Write(prompt + " (format: yyyy-MM-dd HH:mm): ");
                text = Console.ReadLine().Trim();
                isValid = DateTime.TryParseExact(
                            text,
                            "yyyy-MM-dd HH:mm",
                            null,
                            System.Globalization.DateTimeStyles.None,
                            out dateValue);

                if (!isValid)
                {
                    Console.WriteLine("  ❌ Invalid date/time. Use the shown format.");
                }
            }
            while (!isValid);

            return dateValue;
        }

        // Simple e-mail check (has '@' and at least one dot after it)
        public static string ReadRequiredEmail(string prompt)
        {
            string email;
            bool isValid;

            do
            {
                Console.Write(prompt);
                email = Console.ReadLine().Trim();

                int atIndex = email.IndexOf('@');
                int dotIndex = email.LastIndexOf('.');

                isValid = atIndex > 0 && dotIndex > atIndex + 1 && dotIndex < email.Length - 1;

                if (!isValid)
                {
                    Console.WriteLine("  ❌ Please type a valid e-mail address.");
                }
            }
            while (!isValid);

            return email;
        }
    }
}