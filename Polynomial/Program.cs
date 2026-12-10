using Polynomial;
using Polynomial.Simple;

string latex = "35x^{-7}+83.5x^{2}-10+7x^{-1.55}-20x^{23}";

PolyEquation poly = Utility.LatexConvertor(latex);

Console.WriteLine(latex + " = " + poly);

HashSet<double> roots = poly.Solve();

Console.WriteLine();
if (roots.Count == 0)
    Console.WriteLine("No real roots found.");

else
{
    Console.WriteLine("Roots:");
    foreach (var root in roots)
        Console.WriteLine(root);
}

//while (true) Console.ReadLine();