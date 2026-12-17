Console.Write("Enter the first number: ");
int firstNumber = int.Parse(Console.ReadLine());

Console.Write("Enter the second number: ");
int secondNumber = int.Parse(Console.ReadLine());

Console.Write("Enter the third number: ");
int thirdNumber = int.Parse(Console.ReadLine());

if (firstNumber >= secondNumber && firstNumber >= thirdNumber)
{
    Console.WriteLine("The largest number is: " + firstNumber);
}
else if (secondNumber >= firstNumber && secondNumber >= thirdNumber)
{
    Console.WriteLine("The largest number is: " + secondNumber);
}
else
{
    Console.WriteLine("The largest number is: " + thirdNumber);
}

