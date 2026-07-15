
// Работа с файлами и строками

string word = "Hello";
word += "!";
Console.WriteLine(word.Length);

string people = "Alex,Bob,John";
string[] names = people.Split(new char[]{','});//Разбиваем по символу ","
people = string.Join(" ", names); //Объеденяем 
Console.WriteLine(people);

Console.Write("Введите текст: ");
string text = Console.ReadLine(); 
using (FileStream stream = new FileStream("info.txt", FileMode.OpenOrCreate)){
    byte[] arr = System.Text.Encoding.Default.GetBytes(text);

    stream.Write(arr, 0, arr.Length);
}