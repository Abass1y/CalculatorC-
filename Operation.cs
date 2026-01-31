using System;
using System.Collections.Generic;

namespace OpertaionClasses
{
    abstract class Operation
    {
        public double Num1 { get; set; }
        public double Num2 { get; set; }

        public abstract double Excution();
    }

    class Sum : Operation
    {
        public override double Excution() => Num1 + Num2;

    }

    class Sub : Operation
    {
        public override double Excution() => Num1 - Num2;
    }

    class Mul : Operation
    {
        public override double Excution() => Num1 * Num2;

    }

    class Div : Operation
    {
        public override double Excution() => Num1 / Num2;

    }
    class Log : Operation
    {
        public override double Excution() => Math.Log10(Num1);
    }

    class Ln : Operation
    {
        public override double Excution() => Math.Log(Num1);
    }

    class Pow : Operation
    {
        public override double Excution() => Math.Pow(Num1, Num2);
    }
    class Sin : Operation
    {
        public override double Excution() => Math.Sin(Num1);
    }

    class Cos : Operation
    {
        public override double Excution() => Math.Cos(Num1);
    }

    class Tan : Operation
    {
        public override double Excution() => Math.Tan(Num1);
    }

    class Sqrt : Operation
    {
        public override double Excution() => Math.Sqrt(Num1);
    }
}
