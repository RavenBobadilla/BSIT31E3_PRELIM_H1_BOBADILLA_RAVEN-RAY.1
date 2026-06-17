using System;

// Count from 1 to 100
for (int i = 1; i <= 100; i++)
{
    // Rule 1: Is it a multiple of 3 AND 5? (Like 15)
    if (i % 3 == 0 && i % 5 == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    // Rule 2: Is it a multiple of 3? (Like 3, 6, 9)
    else if (i % 3 == 0)
    {
        Console.WriteLine("Fizz");
    }
    // Rule 3: Is it a multiple of 5? (Like 5, 10)
    else if (i % 5 == 0)
    {
        Console.WriteLine("Buzz");
    }
    // Rule 4: If none of those, just say the normal number!
    else
    {
        Console.WriteLine(i);
    }
} 