using System;
using System.Collections.Generic;
using System.Text;

namespace Polynomial.Complex
{
    public class Adder<T1, T2, D1, D2> : IMathematicalObject
        where T1 : IMathematicalElement<D1>
        where T2 : IMathematicalElement<D2>
    {
        protected T1 _left { get; init; }
        protected T2 _right { get; init; }
        public Adder(T1 left, T2 right)
        {
            _left = left;
            _right = right;
        }
        public double Evaluate(double x)
        {
            return _left.Evaluate(x) + _right.Evaluate(x);
        }
        public object Derivative()
        {
            if (_left.Derivative() is not IMathematicalObject derivativeLeft)
                throw new InvalidOperationException("The left function derivative must be a mathematical object.");
            
            if (_right.Derivative() is not IMathematicalObject derivativeRight)
                throw new InvalidOperationException("The right function derivative must be a mathematical object.");

            return new Adder<D1, D2, object, object>(
                derivativeLeft,
                derivativeRight
            );
        }
    }
}
