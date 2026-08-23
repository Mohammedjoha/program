// Defines the class that will contain our method.
public class MathClass
{
    // Defines a void method that accepts two integer parameters.
    public void PerformOperation(int firstNumber, int secondNumber)
    {
        // Performs a mathematical operation on the first integer.
        int result = firstNumber * 2;

        // Displays the result of the operation.
        Console.WriteLine("Result of the operation: " + result);

        // Displays the second integer.
        Console.WriteLine("Second number: " + secondNumber);
    }
}

// Defines the main class of the console application.
class Program
{
    // The Main method is where the program begins execution.
    static void Main(string[] args)
    {
        // Creates an instance of the MathClass class.
        MathClass mathObject = new MathClass();

        // Calls the method using two numbers as arguments.
        mathObject.PerformOperation(10, 5);

        // Calls the method again, specifying the parameters by name.
        mathObject.PerformOperation(firstNumber: 20, secondNumber: 8);

        // Keeps the console window open until the user presses a key.
        Console.ReadKey();
    }
}