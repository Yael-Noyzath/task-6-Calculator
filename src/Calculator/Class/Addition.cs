using System;

namespace Calculator.Operations{
    public class Addition : Operation{
        public override double Compute(double a, double b)
        {

            return (a + b);
        
        }
    }
}