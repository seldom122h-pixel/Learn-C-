
while(true){

    try{
        Console.Write("Введите первое число: ");
        float a = float.Parse(Console.ReadLine());
        Console.Write("Введите второе число: ");
        float b = float.Parse(Console.ReadLine());

        Console.Write("Введите операцию (+)(-)(*)(/): ");
        char operation = Convert.ToChar(Console.ReadLine());

        float result;
        switch (operation){
            case '+':
                result = (a + b);
                Console.WriteLine("Результат: " + result);
                break;
            case '-':
                result = (a - b);
                Console.WriteLine("Результат: " + result);
                break;
            case '*':
                result = (a * b);
                Console.WriteLine("Результат: " + result);
                break;
            case '/':
                if (b == 0){
                    Console.WriteLine("На ноль делить нельзя!");
                    break;
                } else {
                    result = (a / b);
                    Console.WriteLine("Результат: " + result);
                    break; } 
            default:
                Console.WriteLine("Введите операцию!");
                continue;
        }

        Console.Write("Продолжить? (y/n): ");
        char cont = Convert.ToChar(Console.ReadLine());
        if (cont == 'y') { }
        else if (cont == 'n'){
            Console.WriteLine("Bye!");
            break;
        }
        else {
            Console.WriteLine("Введите y/n!"); 
        }

    }
    catch (Exception ex) { 
        Console.WriteLine("Введите корректное значение! ");
    }
}