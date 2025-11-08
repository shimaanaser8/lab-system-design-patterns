using Project_Laboratory_DP.ProxyDesignPattern.Interfeces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.ProxyDesignPattern.contexts
{
    public class RealTestResult : ITestResult
    {
        private string _patientName;

        public RealTestResult(string patientName)
        {
            _patientName = patientName;
            LoadFromDatabase();
        }

        private void LoadFromDatabase()
        {
            Console.WriteLine($"Loading test results for {_patientName}...");
        }

        public void Display()
        {
            Console.WriteLine($"Displaying test results for {_patientName}");
        }
    }
}
