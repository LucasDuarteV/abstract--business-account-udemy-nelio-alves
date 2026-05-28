using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Entities
{
    class SavingAccount : Account
    {
        public double InteresRate { get; set; }

        public SavingAccount()
        {

        }

        public SavingAccount(int number, string holder, double balance, double interesRate)
            : base(number , holder , balance)
        {
            InteresRate = interesRate;
        }

        public void UpdateBalance()
        {
            Balance += Balance * InteresRate;
        }

        public override void WithDrawn(double amount)
        {
            base.WithDrawn(amount);
            Balance -= 2.0;
        }
    }
}
