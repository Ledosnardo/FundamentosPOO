using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class BankAccount
    {
        public Customer Customer { get; private set; }
        public Agency Agency { get; private set; }
        private double _balance;

        public BankAccount(Customer customer, Agency agency, double balance)
        {
            if (customer == null)
                throw new ArgumentException("A conta deve ter um cliente.");
            if (agency == null)
                throw new ArgumentException("A conta deve pertencer a uma agência.");
            if (balance <= 10)
                throw new ArgumentException("O saldo inicial deve ser superior a R$10,00.");

            Customer = customer;
            Agency = agency;
            _balance = balance;
        }

        public double Balance => _balance;

        public double Saque(double valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do saque deve ser maior que zero.");

            if (valor > _balance)
                throw new InvalidOperationException("Saldo insuficiente para realizar o saque.");

            _balance -= valor;
            return _balance;
        }
    }
}
