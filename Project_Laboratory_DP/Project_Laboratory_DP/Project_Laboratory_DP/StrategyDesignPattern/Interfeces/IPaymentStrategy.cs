using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.StrategyDesignPattern.Interfeces
{
    public interface IPaymentStrategy
    {
        void Pay(double amount);
    }
}
