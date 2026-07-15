
// Массивы

byte[] array = new byte[5]; //Выделяем память для массива
array[0] = 5;
array[1] = 15;
array[2] = 25;
array[3] = 35;
array[4] = 45;

//Console.Write("El: " + array[2]);

string[] words = new string[] {"John", "Alex", "Bob"};

for  (int i = 0; i < words.Length; i++){
    Console.Write(" " + words[i]);
}

short[] nums = new short[5];
Random random = new Random();

for (byte i = 0; i < nums.Length; i++){
    nums[i] = Convert.ToInt16(random.Next(5, 15));
    Console.Write(" " + nums[i]);
}
