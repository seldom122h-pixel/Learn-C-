
//Создание функций
static void Hello(){
    string name;
    Console.Write("Enter your name: ");
    name = Console.ReadLine();
    Console.WriteLine($"Hello, {name}!");
}
static void summa(int a, int b){
    Console.WriteLine("Result: " + (a + b));
}
public static int Multiplication(int x, int y){
    return x * y;
} //Возврощает int

//Вызов функции
Hello();
summa(5, 10);
int result = Multiplication(2, 10);
Console.WriteLine(result);
