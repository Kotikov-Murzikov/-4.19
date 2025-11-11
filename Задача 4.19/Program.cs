
Console.Write("Введите площадь круга: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите площадь равностороннего треугольника: ");
double b = Convert.ToDouble(Console.ReadLine());

double t;
t = Math.Sqrt((4 * b)/Math.Sqrt(3));
double z = Math.Round(t, 2);

double p;
p = (z * Math.Sqrt(3))/2;
double s = Math.Round(p, 2);
double i;
i = Math.Sqrt(a / 3.14);
double o = Math.Round(i, 2);

double r;
r = (z * Math.Sqrt(3)) / 3;
double f = Math.Round(r, 2);
double u;
u = o * 2; 
double w = Math.Round(u, 2);

if (w <= s)
{
    Console.WriteLine($"Круг поместится в треугольнике.");
}
else
{
    Console.WriteLine($"Круг не поместится в треугольнике.");
}

if (f <= o)
{
    Console.WriteLine($"Треугольник поместится в круге.");
}
else
{
    Console.WriteLine($"Треугольник не поместится в круге.");
}