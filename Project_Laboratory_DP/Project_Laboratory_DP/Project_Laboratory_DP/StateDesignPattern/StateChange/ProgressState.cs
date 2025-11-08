using Project_Laboratory_DP;
using Project_Laboratory_DP.StateDesignPattern.IInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project_Laboratory_DP.StateDesignPattern.States
{
    internal class ProgressState : ITestState
    {
        public void Handle(Test test)
        {
            Console.WriteLine($"Test '{test.Name}' is now 'In Progress'.");
            test.State = new CompletedState();
        }

    }
}
