using MathOperationsWithMixedNumbers_20260311;

Console.WriteLine("Please enter a whole number a: ");
bool isNum1 = int.TryParse(Console.ReadLine(), out int wholeNum);

Console.WriteLine("Please enter a whole number b: ");
bool isNum2 = int.TryParse(Console.ReadLine(), out int numerator);

Console.WriteLine("Please enter a whole number c: ");
bool isNum3 = int.TryParse(Console.ReadLine(), out int denominator);

MixedNumber mixedNumber = new MixedNumber(wholeNum, numerator, denominator);
