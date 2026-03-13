using System;
using System.Collections.Generic;
using System.Text;

namespace ООП2
{
    internal class ElectricCar : Car
    {
        public int BatteryCapacity;
        public ElectricCar(string brand, string model, double baseprice, int battery) : base(brand, model, baseprice)
        {
            BatteryCapacity = battery;
        }
        public double GetTax()
        {
            
            return BasePrice * 0.05;

        }
        public override void GetInfo() // Переопределяем метод родителя
        {
            Console.WriteLine($"Электрокар: {Brand} {Model}, Цена: {BasePrice}, Батарея: {BatteryCapacity} кВт/ч");
        }

    }
}
