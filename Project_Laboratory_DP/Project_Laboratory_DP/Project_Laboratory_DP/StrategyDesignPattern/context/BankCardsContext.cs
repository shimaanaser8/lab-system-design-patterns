using Project_Laboratory_DP.StrategyDesignPattern.Interfeces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.StrategyDesignPattern.context
{
    public class BankCardsContext
    {
        IBanckCardTypes CardTypes { get; set; }
      
        public void SetBanlCardStrategy(IBanckCardTypes banckCardTypes)
        {
            CardTypes = banckCardTypes;
        }
        public void Pay(double amount)
        {
            CardTypes.CardBehavior( amount);
        }
    }
}
