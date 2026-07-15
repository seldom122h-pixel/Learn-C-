
Console.WriteLine("Enter --> .help <-- for the command list. ");

while (true)
{
    
    Console.Write(">>> ");
    string cmd = Console.ReadLine();

    if(cmd == ".clear")
    {
        Console.Clear();
    }
    else if(cmd == ".help") 
    {
        Console.WriteLine("commands --> .clear / .time / .date / .MemoryGame / .exit ");
    }
    else if (cmd == ".time")
    {
        DateTime currentTime = DateTime.Now; 
        Console.WriteLine(currentTime.ToString("HH:mm:ss"));
    }
    else if (cmd == ".date")
    {
        DateTime currentDate = DateTime.Today;
        Console.WriteLine(currentDate.ToShortDateString());
    }
    else if (cmd == ".exit" || cmd == ".ex")
    {
        break;
    }
    else if (cmd == ".MemoryGame" || cmd == ".MG")
    {
        Console.WriteLine("Memory Game. Начинаем игру! ");
        Random rnd = new Random();

        while (true)
        {

            try
            {
                Console.Write("Выберите уровень сложности (1/2) ИЛИ Выход(3): ");
                byte diff = Convert.ToByte(Console.ReadLine());


                if (diff == 1)
                {
                    Console.WriteLine("Вы выбрали лёгкий режим. Стартуем!");

                    int[] EASYarray = new int[4];

                    for (int i = 0; i < EASYarray.Length; i++)
                    {
                        EASYarray[i] = rnd.Next(1, 10);
                    }

                    Console.WriteLine("Запомните: " + string.Join(" ", EASYarray));

                    Thread.Sleep(3000);
                    Console.Clear();

                    Console.Write("Введите числа через пробел: ");
                    string input = Console.ReadLine();

                    string[] parts = input.Split(' ');
                    int[] userNumbers = new int[parts.Length];

                    for (int i = 0; i < parts.Length; i++)
                    {
                        userNumbers[i] = int.Parse(parts[i]);
                    }

                    bool win = true;
                    for (int i = 0; i < EASYarray.Length; i++)
                    {
                        if (EASYarray[i] != userNumbers[i])
                        {
                            win = false;
                            break;
                        }
                    }

                    if (win)
                        Console.WriteLine("Победа!");
                    else
                        Console.WriteLine("Ошибка! Правильный ряд: " + string.Join(" ", EASYarray));
                }
                else if (diff == 2)
                {
                    Console.WriteLine("Вы выбрали сложный режим. Стартуем!");

                    int[] HARDarray = new int[6];

                    for (int i = 0; i < HARDarray.Length; i++)
                    {
                        HARDarray[i] = rnd.Next(1, 10);
                    }

                    Console.WriteLine("Запомните: " + string.Join(" ", HARDarray));

                    Thread.Sleep(1500);
                    Console.Clear();

                    Console.Write("Введите числа через пробел (Без пробела в конце!): ");
                    string input = Console.ReadLine();

                    string[] parts = input.Split(' ');
                    int[] userNumbers = new int[parts.Length];

                    for (int i = 0; i < parts.Length; i++)
                    {
                        userNumbers[i] = int.Parse(parts[i]);
                    }

                    bool win = true;
                    for (int i = 0; i < HARDarray.Length; i++)
                    {
                        if (HARDarray[i] != userNumbers[i])
                        {
                            win = false;
                            break;
                        }
                    }
                    if (win)
                        Console.WriteLine("Победа!");
                    else
                        Console.WriteLine("Ошибка! Правильный ряд: " + string.Join(" ", HARDarray));
                }
                else if (diff == 3)
                {
                    Console.WriteLine("Bye!");
                    break;
                }
                else
                {
                    Console.WriteLine("Выберите 1/2 !");
                    continue;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Неверное значение!");
                continue;

            }
        }
        continue;
    }
    else {
        Console.WriteLine("Invalid command!");
    }
}