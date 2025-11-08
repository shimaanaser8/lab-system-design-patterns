using Project_Laboratory_DP.StateDesignPattern;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Laboratory_DP.IteratorDesignPattern
{
    public interface IIterator<T>
    {
        bool HasNext();
        T Next();
    }

    public interface IAggregate<T>
    {
        IIterator<T> CreateIterator();
    }

    public class TestIterator : IIterator<Test>
    {
        private  List<Test> _tests;
        private int _currentIndex = 0;

        public TestIterator(List<Test> tests)
        {
            _tests = tests;
        }

        public bool HasNext()
        {
            return _currentIndex < _tests.Count;
        }

        public Test Next()
        {
            if (!HasNext())
                throw new InvalidOperationException("No more elements.");

            return _tests[_currentIndex++];
        }
    }

    public class TestCollection : IAggregate<Test>
    {
        private List<Test> _tests = new List<Test>();

        public void AddTest(Test test)
        {
            _tests.Add(test);
        }

        public IIterator<Test> CreateIterator()
        {
            return new TestIterator(_tests);
        }
    }

    public class Test
    {
        public string Name { get; set; }
    }
}
