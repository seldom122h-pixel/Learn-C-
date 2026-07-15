
// Обработчик исключений. Оператор try-catch

try{
    Console.Write("Enter a number: ");
    int num = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Ok - " + num);

} catch (FormatException){
    Console.WriteLine("Invalid value!");
}

try{
    int a = 10, b = 0;
    int result = a / b;
    Console.WriteLine(result); 
}
catch (DivideByZeroException){
    Console.WriteLine("Invalid!");
} finally {
    Console.WriteLine("Программа завершена!");
}
