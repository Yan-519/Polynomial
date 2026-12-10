namespace Polynomial.Complex
{
    // Things like sqrt, log, sin, cos, etc. are singular functions. This struct is used to apply those functions to polynomials.
    public class SingularApplier<T1, T2, D1, D2>
        : IMathematicalObject

        where T1 : IMathematicalElement<D1>
        where T2 : IMathematicalElement<D2>
        where D2 : IMathematicalObject  
    {
        private T1 _outFunc { init; get; }
        private T2 _innerFunc { init; get; }

        public SingularApplier(T1 outFunc, T2 innerFunc)
        {
            _outFunc = outFunc;
            _innerFunc = innerFunc;
        }

        public double Evaluate(double x)
        {
            return _outFunc.Evaluate(_innerFunc.Evaluate(x));
        }

        public object Derivative()
        {
            if (_outFunc.Derivative() is not IMathematicalObject derivativeOutFunc)
                throw new InvalidOperationException("The outer function derivative must be a mathematical object.");

            return new Multiplier<SingularApplier<IMathematicalObject, T2, object, D2>, D2, object, object>(
                new SingularApplier<IMathematicalObject, T2, object, D2>(
                    derivativeOutFunc,
                    _innerFunc
                ),
                _innerFunc.Derivative()
            );
        }
    }
}
