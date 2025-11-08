using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.SingletonDesignPattern
{
    public class Singleton_Database_Connection
    {
        private static Singleton_Database_Connection _instance;
        private static  object _lock = new object();

        private Singleton_Database_Connection()
        {
            Console.WriteLine("Database Connection Established.");
        }

        public static Singleton_Database_Connection GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Singleton_Database_Connection();
                    }
                }
            }
            return _instance;
        }

        public void Query(string sql)
        {
            Console.WriteLine($"Executing Query: {sql}");
        }
    }
}
