using System.Numerics;

namespace Polynomial
{
    //public interface IMathematicalElement
    //{
    //    double Evaluate(double x);

    //    IMathematicalElement Derivative();
    //}

    //public interface IMathematicalElement<T> //: //IMathematicalElement,
    //    //IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>,
    //    //IMultiplyOperators<T, double, T>, IDivisionOperators<T, double, T>,
    //    //IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>
    //    where T : IMathematicalElement<T>
    //{
    //    double Evaluate(double x);

    //    T Derivative();
    //}

    public interface IMathematicalElement<TDerivative>
    {
        double Evaluate(double x);

        TDerivative Derivative();
    }

    public interface IMathematicalObject : IMathematicalElement<object>;

    public readonly struct ISingularElement(double Coefficient)
    {
        //protected double Coefficient { get; init; }
    }
}
