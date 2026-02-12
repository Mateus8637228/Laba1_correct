using System;

class Program
{
    static void Main()
    {
        int valueA, exponentN, powerResult, inputNumber, secondDigit, firstDigit, remainingPart, modifiedNumber, finalAnswer, tempValue, digitCount;

        Console.WriteLine("Task 1 \nEnter A: ");

        valueA = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter N: ");
        exponentN = Convert.ToInt32(Console.ReadLine());

        powerResult = 1;

        for (int loopCounter = 0; loopCounter < exponentN; ++loopCounter) powerResult *= valueA;
        Console.WriteLine($"{valueA}^{exponentN} = {powerResult}");

        Console.WriteLine("\nTask 2 \nEnter x (>=100): ");
        inputNumber = Convert.ToInt32(Console.ReadLine());

        tempValue = inputNumber;
        digitCount = 0;

        while (tempValue > 0)
        {
            tempValue /= 10; ++digitCount;
        }

        secondDigit = (inputNumber / (int)Math.Pow(10, digitCount - 2)) % 10;
        firstDigit = inputNumber / (int)Math.Pow(10, digitCount - 1);
        remainingPart = inputNumber % (int)Math.Pow(10, digitCount - 2);
        modifiedNumber = firstDigit * (int)Math.Pow(10, digitCount - 2) + remainingPart;
        finalAnswer = modifiedNumber * 10 + secondDigit;

        Console.WriteLine($"x = {inputNumber}\nResult n = {finalAnswer}");
    }
}