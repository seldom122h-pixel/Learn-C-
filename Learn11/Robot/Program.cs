
// Создание классов. Введение в C# ООП 

using Learn11.Robot;

Robot shturman = new Robot();
shturman.setInfo("Штурман", 2040, new byte[] {100, 200});
shturman.writeInfo();

Robot killer = new Robot();
killer.setInfo("Киллер", 2560, new byte[] {200, 150});

killer.writeInfo();
