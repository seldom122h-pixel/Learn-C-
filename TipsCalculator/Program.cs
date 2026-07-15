
//Калькулятор чаевых

Console.WriteLine("💰 Добро пожаловать в калькулятор чаевых! ");

try{
    Console.Write("Введите сумму счёта (₽): ");
    int check = Convert.ToInt32(Console.ReadLine());
    if (check == 0 || check < 0){
        Console.WriteLine("Неверное значение! ");
    }
    else{
        Console.WriteLine("     Выберите процент чаевых:        ");
        Console.WriteLine("     1 — 5%      5 — 25%        ");
        Console.WriteLine("     2 — 10%     6 - 30%        ");
        Console.WriteLine("     3 — 15%     7 - 35%        ");
        Console.WriteLine("     4 — 20%     8 - 40%       ");

        Console.Write(">> ");
        int tips = Convert.ToInt32(Console.ReadLine());
        float TipAmount;

        switch (tips)
        {
            case 1:
                TipAmount = (check * 5) / 100;
                break;
            case 2:
                TipAmount = (check * 10) / 100;
                break;
            case 3:
                TipAmount = (check * 15) / 100;
                break;
            case 4:
                TipAmount = (check * 20) / 100;
                break;
            case 5:
                TipAmount = (check * 25) / 100;
                break;
            case 6:
                TipAmount = (check * 30) / 100;
                break;
            case 7:
                TipAmount = (check * 35) / 100;
                break;
            case 8:
                TipAmount = (check * 40) / 100;
                break;
            default:
                Console.WriteLine("Введите коректнное значение");
                break;
        }

        Console.WriteLine($"Сумма чаевых: {TipAmount}");
        Console.WriteLine($"Итого к оплате: {check + TipAmount}");
    }
}
catch (Exception ex) {
    Console.WriteLine("Неверное значение!");
}
