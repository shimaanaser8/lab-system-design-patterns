using Project_Laboratory_DP.StateDesignPattern;
using Project_Laboratory_DP.StateDesignPattern.IInterfaces;
using Project_Laboratory_DP.StateDesignPattern.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.StateDesignPattern
{
    public class Test
    {
        public string Name { get; set; }
        public ITestState State { get; set; }

        public Test(string name)
        {
            Name = name;
            State = new NewTestState();
        }

        public void NextState()
        {
            State.Handle(this);
        }
    }
}
