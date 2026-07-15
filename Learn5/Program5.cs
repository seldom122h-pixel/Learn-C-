
// for - While

for (int i = 1; i < 10; i++){ //Изначально 1, До 10, Добавляем 1
    Console.WriteLine(i); //Выводим
}

for (int i = 0; i < 20; i++){
    if (i % 2 == 0){
        Console.WriteLine(i);
    }
}

string stop = "stop";
while (true){
    Console.Write("Enter stop-word: ");
    string exit = Console.ReadLine();
    if (exit == "stop"){
        break;
    }
    else {
        continue;
    }
}

