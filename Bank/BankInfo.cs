using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class BankInfo
    {
        public string Name { get; private set; }
        public int BankNumber { get; private set; }

        public BankInfo(string name, int bankNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome do banco é obrigatório.");

            if (bankNumber <= 0)
                throw new ArgumentException("O número do banco deve ser positivo.");

            Name = name;
            BankNumber = bankNumber;
        }
    }
}
