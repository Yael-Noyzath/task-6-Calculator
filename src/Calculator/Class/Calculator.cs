using System;
using Calculator.Operations;
using System.Collections.Generic;

namespace Calculator
{
    public class Calculator
    {
        private Parser p = new Parser();
        private OrderOfOperations o = new OrderOfOperations();
        private List<string> inputList = new List<string>();

        public double Calculate(string input)
        {
            inputList = p.dataList(input);
            return o.Evaluator(inputList);
        }
    }
}
