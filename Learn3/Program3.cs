
Console.Write("Введите первое число: ");
float input1, input2;
input1 = float.Parse(Console.ReadLine());

Console.Write("Введите второе число: ");
input2 = float.Parse(Console.ReadLine());

Console.Write("Введите операцию (+)(-)(/)(*): ");
string operation;
operation = Console.ReadLine();

if (operation == "+"){
    float result = input1 + input2;
    Console.WriteLine("Результат: " + result);
}
else if(operation == "-"){
    float result = input1 - input2;
    Console.WriteLine("Результат: " + result);
}
else if (operation == "*")
{
    float result = input1 * input2;
    Console.WriteLine("Результат: " + result);
}
else if (operation == "/")
{
    float result = input1 / input2;
    Console.WriteLine($"Результат: {result}");
}
else
{
    Console.WriteLine("Неверное значение!");
}
