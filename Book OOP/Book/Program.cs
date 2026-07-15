using System;

namespace Learn11.Book
{
    class Program
    {
        static void Main()
        {
            Book Book1 = new Book();
            Book1.setInfo("Война и мир", "Толстой", "Роман", 1300);
            Book1.writeInfo();

            Book Book2 = new Book();
            Book2.setInfo("Мастер и Маргарита", "Булгаков ", "Роман", 480);
            Book2.writeInfo();

            Book Book3 = new Book();
            Book3.setInfo("1984", "Оруэлл", "Антиутопия", 328);
            Book3.writeInfo();

            Decalogy Book4 = new Decalogy();
            Book4.Toms = 10;
            Book4.setInfo("Малазанская книга павших", "Стивен Эриксон", "Фэнтези", 11000);
            Book4.writeInfo();
            Book4.WriteToms();


            
        }
    }
}