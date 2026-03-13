using System;
using System.Collections.Generic;
using System.Text;

namespace ООП2
{
    internal class Car
    {
        public string Brand;
        public string Model;
        public double BasePrice;
        

        public Car(string brand, string model, double baseprice)
        {
            Brand = brand;
            Model = model;
            BasePrice = baseprice;
            
        }
        public virtual void GetInfo() // Добавим virtual, чтобы потом переопределить
        {
            Console.WriteLine($"Машина: {Brand} {Model}, Цена: {BasePrice}");
        }
    }
}
