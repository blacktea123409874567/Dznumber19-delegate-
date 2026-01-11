using ДЗ__19;
// Task 1



class Program
{
    public static void DisplayPopup(string message)
    {
        Console.WriteLine($"Всплывающее уведомление: {message}");
    }

    public static void SendEmail(string message)
    {
        Console.WriteLine($"Email отправлен: {message}");
    }

    public static void LogToFile(string message)
    {
        Console.WriteLine($"Сообщение записано в лог: {message}");
    }

    public static void Main()
    {

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("task 1");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine();

        AlertSystem alertSystem = new AlertSystem(3);
        alertSystem.AddAlertHandler(DisplayPopup);
        alertSystem.AddAlertHandler(SendEmail);
        alertSystem.AddAlertHandler(LogToFile);

        alertSystem.SendAlert("Это тестовое сообщение.");


        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("task 2");
        Console.ForegroundColor  = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine();

        // Task 2
        Operation addOperation = Add;
        Operation subtractOperation = Subtract;
        Operation multiplyOperation = Multiply;
        Operation divideOperation = Divide;

        ExecuteAndPrint(addOperation, 10, 5);
        ExecuteAndPrint(subtractOperation, 10, 5);
        ExecuteAndPrint(multiplyOperation, 10, 5);
        ExecuteAndPrint(divideOperation, 10, 5);


        try
        {
            ExecuteAndPrint(divideOperation, 10, 0);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine(ex.Message);
        }


        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("task 3");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine();
        // Task 3

        TextProcessor textProcessor = new TextProcessor();
        textProcessor.AddProcessor(ConvertToUpper);
        textProcessor.AddProcessor(ConvertToLower);
        textProcessor.AddProcessor(ReverseText);
        
        textProcessor.ProcessText("Hello World");

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("task 4");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine();
        //task 4

        DataValidator validator = new DataValidator(5);

        validator.AddValidator("Не пустая строка", DataValidator.IsNotEmpty);
        validator.AddValidator("Минимальная длина > 3", DataValidator.HasMinLength);
        string[] testStrings = { "", "abc", "abcd", "valid data" };
        foreach (var testString in testStrings)
        {
            validator.ValidateData(testString);
            Console.WriteLine();
        }




        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("task 5");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine();

        // Task 5


        Scheduler scheduler = new Scheduler();

        scheduler.ScheduleTask(() => Console.WriteLine("Задача 1 выполнена."), "Задача 1");
        scheduler.ScheduleTask(() => Console.WriteLine("Задача 2 выполнена."), "Задача 2");

        scheduler.ExecuteAll();


    }




    // Task 2



    public delegate double Operation(double a, double b);


    public static double Add(double a, double b) => a + b;
    public static double Subtract(double a, double b) => a - b;
    public static double Multiply(double a, double b) => a * b;
    public static double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Деление на ноль невозможно.");
        return a / b;
    }

    public static void ExecuteAndPrint(Operation operation, double a, double b)
    {
        double result = operation(a, b);
        Console.WriteLine($"Результат: {result}");
    }






// Task 3




    public static string ConvertToUpper(string input) => input.ToUpper();
    public static string ConvertToLower(string input) => input.ToLower();
    public static string ReverseText(string input) => new string(input.ToCharArray().Reverse().ToArray());



}