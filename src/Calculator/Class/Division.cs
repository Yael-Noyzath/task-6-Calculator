using System;

namespace Calculator.Operations{
    public class Division : Operation
    {
        public override double Compute(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException();
            return a / b;
        }
    }
}
