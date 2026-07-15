
// Игра - Битва чисел, на память и внимание.
using System.Linq;

while (true){

    Console.Write("Выберите сложность 1/2/3 : ");
    byte complexity = Convert.ToByte(Console.ReadLine());

    int[] easyArr = new int[4];
    int[] midArr = new int[6];
    int[] hardArr = new int[8];
    Random rnd = new Random();


    switch (complexity) {
        case 1:
            Console.WriteLine("Вы выбрали легкий режим. Начинаем игру! ");
            for (int i = 0; i < easyArr.Length; i++){
                easyArr[i] = rnd.Next(1, 9);
                
            }
            Console.WriteLine("Запомните: " + string.Join(" ", easyArr));
            Thread.Sleep(2500);
            Console.Clear();


            Console.Write("Введите числа через пробел: ");
 
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            bool win = true;
            for (int i = 0; i < easyArr.Length; i++){
                if (easyArr[i] != userNumbers[i]){
                    win = false;
                    break;
                }
            }

            if (win)
                Console.WriteLine("Победа! Все числа угаданы!");
            else
                Console.WriteLine("Поражение! Попробуйте ещё раз.");

            Console.Write("Продолжить? (y/n): ");
            char cont = Convert.ToChar(Console.ReadLine());
            if (cont == 'y') continue;
            else if (cont == 'n') break;

            break;

        case 2:
            Console.WriteLine("Вы выбрали средний режим. Начинаем игру! ");


            break;

        case 3:
            Console.WriteLine("Вы выбрали сложный режим. Начинаем игру! ");


            break;
    }
}





