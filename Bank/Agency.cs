using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Agency
    {
        public int Number { get; private set; }
        public string Cep { get; private set; }
        public string Phone { get; private set; }
        public BankInfo Bank { get; private set; }

        public Agency(int number, string cep, string phone, BankInfo bank)
        {
            if (number <= 0)
                throw new ArgumentException("O número da agência deve ser positivo.");
            if (string.IsNullOrWhiteSpace(cep))
                throw new ArgumentException("O CEP é obrigatório.");
            if (bank == null)
                throw new ArgumentException("A agência deve pertencer a um banco.");

            Number = number;
            Cep = cep;
            Phone = phone;
            Bank = bank;
        }
    }
}
