using Nexus.Calculator;
using System.Globalization;

decimal total = InvoiceCalculator.Add(100.00m, 25.00m);
if (total != 130.00m)
{
    throw new Exception($"Expected 130.00 but got {total.ToString("C", CultureInfo.CurrentCulture)}");
}

Console.WriteLine(total.ToString("F2", CultureInfo.CurrentCulture));
