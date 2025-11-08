using Project_Laboratory_DP.ProxyDesignPattern.Interfeces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.ProxyDesignPattern.contexts
{
    public class Proxy_Access_Results : ITestResult
    {
        private RealTestResult _realTestResult;
        private string _patientName;

        public Proxy_Access_Results(string patientName)
        {
            _patientName = patientName;
        }

        public void Display()
        {
            if (_realTestResult == null)
            {
                _realTestResult = new RealTestResult(_patientName);
            }
            _realTestResult.Display();
        }
    }
}
