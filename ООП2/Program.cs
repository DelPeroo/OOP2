using ООП2;


Console.WriteLine("=== Система регистрации электромобилей ===");
Console.WriteLine();
Console.Write("Введите емкость батареи для вашей Tesla (кВт/ч): ");
string input = Console.ReadLine();
if (int.TryParse(input, out int battery))
{
    ElectricCar tesla = new ElectricCar("Tesla", "Model 3", 50000, battery);
    Console.WriteLine("\n--- Информация об автомобиле ---");
    tesla.GetInfo();
    double nalog = tesla.GetTax();
    Console.WriteLine("--------------------------------");
    Console.WriteLine($"Налог на владение: {nalog:N0} руб."); 
    Console.WriteLine("--------------------------------");
}
else
{
    Console.WriteLine("Ошибка: Введено неверное числовое значение емкости.");
}





Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey();