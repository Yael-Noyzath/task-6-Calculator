using System;

namespace Calculator.Operations
{
    public class Subtraction: Operation
    {
        public override double Compute(double a, double b)
        {
            return a - b;
        }
    }
}
