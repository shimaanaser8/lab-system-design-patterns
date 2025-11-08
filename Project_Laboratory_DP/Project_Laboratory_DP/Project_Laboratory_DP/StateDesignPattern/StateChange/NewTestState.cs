using Project_Laboratory_DP.StateDesignPattern.IInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.StateDesignPattern.States
{
    public class NewTestState : ITestState
    {
        public void Handle(Test test)
        {
            Console.WriteLine($"Test '{test.Name}' is now in 'New' state.");
            test.State = new ProgressState();
        }


    }
}
