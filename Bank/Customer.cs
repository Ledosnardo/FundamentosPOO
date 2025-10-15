using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Customer
    {
        public string Name { get; private set; }
        public string Phone { get; private set; }
        public int Age { get; private set; }

        public Customer(string name, string phone, int age)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome é obrigatório.");
            if (age <= 0)
                throw new ArgumentException("A idade deve ser positiva.");

            Name = name;
            Phone = phone;
            Age = age;
        }

        public string GetAgeInRoman()
        {
            return ToRoman(Age);
        }

        private string ToRoman(int number)
        {
            if (number < 1 || number > 3999) return "N/A";

            var map = new[]
            {
                new { Value = 1000, Symbol = "M" },
                new { Value = 900, Symbol = "CM" },
                new { Value = 500, Symbol = "D" },
                new { Value = 400, Symbol = "CD" },
                new { Value = 100, Symbol = "C" },
                new { Value = 90, Symbol = "XC" },
                new { Value = 50, Symbol = "L" },
                new { Value = 40, Symbol = "XL" },
                new { Value = 10, Symbol = "X" },
                new { Value = 9, Symbol = "IX" },
                new { Value = 5, Symbol = "V" },
                new { Value = 4, Symbol = "IV" },
                new { Value = 1, Symbol = "I" }
            };

            string result = "";
            foreach (var item in map)
            {
                while (number >= item.Value)
                {
                    result += item.Symbol;
                    number -= item.Value;
                }
            }
            return result;
        }
    }
}
