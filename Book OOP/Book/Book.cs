using System;
using System.Collections.Generic;
using System.Text;

//Указатель this в классах + Аксессоры «get» и «set»

namespace Learn11.Book
{
     public class Book{

        private string title;
        private string author;
     
        
        private string genre;
        private int pages;
        
        public int Pages{
            get{ return this.pages; } //Полученеи значения

            set{
                if (value > 1)  //Установка значения + проверка 
                    this.pages = value;
                else
                    Console.WriteLine("Invalid value!");
            }
                
        }

        public void setInfo(string title, string author, string genre, int pages){
            this.title = title; //Обращаемся к элементам класса
            this.author = author;
            this.genre = genre;
            this.Pages = pages;
        }

        public void writeInfo(){
            Console.WriteLine($"Название: {this.title} | Автор: {this.author} | Страниц: {this.pages} | Жанр: {this.genre}");
        }


    }
}
