using Project_Laboratory_DP.StrategyDesignPattern.Interfeces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.StrategyDesignPattern.BankCard
{
    public class PrepaidCards : IBanckCardTypes
    {
        public void CardBehavior(double amount)
        {
            Console.WriteLine($"Paid {amount}  using Prepaid Cards ");
        }
    }
}
