using System;
using System.Collections.Generic;
using System.Text;

namespace Polynomial.Complex
{
    public class Multiplier<T1, T2, D1, D2> :
        IMathematicalElement<
            object
        >
        where T1 : IMathematicalElement<D1>
        where T2 : IMathematicalElement<D2>
    {
        protected T1 _left { get; init; }
        protected T2 _right { get; init; }

        public Multiplier(T1 left, T2 right)
        {
            _left = left;
            _right = right;
        }

        public double Evaluate(double x)
        {
            return _left.Evaluate(x) * _right.Evaluate(x);
        }

        public object Derivative()
        {
            throw new NotImplementedException();
        }
    }
}
