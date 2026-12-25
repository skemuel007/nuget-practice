using Nexus.Calculator;
using System.Globalization;

decimal total = InvoiceCalculator.Add(100.00m, 30.00m);
if (total != 130.00m)
{
    throw new Exception($"Expected 130.00 but got {total.ToString("C", CultureInfo.CurrentCulture)}");
}

Console.WriteLine(total.ToString("F2", CultureInfo.CurrentCulture));

decimal adjustedTotal = InvoiceCalculator.Add(120.50m, -9.50m);
if (adjustedTotal != 111.00m)
{
    throw new Exception($"Expected 111.00 but got {adjustedTotal.ToString("C", CultureInfo.CurrentCulture)}");
}

Console.WriteLine(adjustedTotal.ToString("F2", CultureInfo.CurrentCulture));
