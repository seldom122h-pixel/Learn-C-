
// Цикл «foreach» для работы с массивами. Generics

short[] nums = { 1, 2, 3, 4, 5 };
foreach (short el in nums){ 
    Console.Write(" " + el);}

List<int> Garray = new List<int>() {7, 9, 15, 44};

Garray.Add(120);
Garray.Add(5360);
Garray.Add(1024);

Garray.Sort();

foreach (int el in Garray){ Console.Write(" " + el);}