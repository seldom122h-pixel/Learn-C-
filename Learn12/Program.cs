
//Конструкторы классов. Модификатор static

using Learn11.Robot;
using System.Xml.Linq;

Robot shturman = new Robot("Штурман", 2040, new byte[] { 100, 200 });  //Спец.Конструктор 
shturman.writeInfo();

Robot killer = new Robot(); //Используется конструктор по умолчанию
killer.setInfo("Киллер", 2560, new byte[] { 200, 150 });

killer.writeInfo();



