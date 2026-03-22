
Console.Write("Введите первое число: ");
string firstArgInput = Console.ReadLine();
double firstArg;
bool isSuccessFirstInput = double.TryParse(firstArgInput, out firstArg);
if (!isSuccessFirstInput)
{
    Console.Write("Введите первое ЧИСЛО, ПОЖАЛУЙСТА, ПРАВИЛЬНО!: ");
    firstArgInput = Console.ReadLine();
    isSuccessFirstInput = double.TryParse(firstArgInput, out firstArg);
    if (!isSuccessFirstInput)
    {
        Console.WriteLine("ЛОХ! АПХПАХПАХПАХАПХАПХ");
        return;
    }
}

Console.Write("Введите второе число: ");
string secondArgInput = Console.ReadLine();
double secondArg;
bool isSuccessSecondInput = double.TryParse(secondArgInput, out secondArg);
if (!isSuccessSecondInput)
{
    Console.Write("Введите первое ЧИСЛО, ПОЖАЛУЙСТА, ПРАВИЛЬНО!: ");
    secondArgInput = Console.ReadLine();
    isSuccessSecondInput = double.TryParse(secondArgInput, out secondArg);
    if (!isSuccessSecondInput)
    {
        Console.WriteLine("ЛОХ, но первый раз ввел! ПАХПАХПАХПАХПАХПАХПАХ");
        return;
    }
}

Console.Write("Введите желаемую операцию(+, -, *, /, max, odd): ");
string operation = Console.ReadLine();

double result;
switch (operation)
{
    case "+":
        result = firstArg + secondArg;
        break;
    case "-":
        result = firstArg - secondArg;
        break;
    case "*":
        result = firstArg * secondArg;
        break;
    case "/":
        result = firstArg / secondArg;
        break;
    default:
        Console.WriteLine($"Знак \"operation\": {operation} не известен!");
        return;
}

Console.WriteLine($"{firstArg} {operation} {secondArg} = {result}");