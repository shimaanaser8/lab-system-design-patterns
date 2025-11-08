using Project_Laboratory_DP.StateDesignPattern;
using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 using Project_Laboratory_DP;
using Project_Laboratory_DP.StateDesignPattern.IInterfaces;

namespace Project_Laboratory_DP.StateDesignPattern.States
{
    public class CompletedState : ITestState
    {
        public void Handle(Test test)
        {
            Console.WriteLine($"Test '{test.Name}' has been 'Completed'.");
        }

     
       
    }
}
