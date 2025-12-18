using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите категорию услуги:");
        Console.WriteLine("1. Паспорт");
        Console.WriteLine("2. Штрафы");
        Console.WriteLine("3. Регистрация ИП");

        int choice = Convert.ToInt32(Console.ReadLine());
        Random rnd = new Random();
        int ticketNumber = rnd.Next(1000, 9999);
        Console.WriteLine($"Ваш талон: #{ticketNumber}");

        DateTime currentDate = DateTime.Now;

        switch (choice)
        {
            case 1:
                Console.Write("ФИО: ");
                string fullName = Console.ReadLine();
                Console.Write("Серия и номер паспорта: ");
                string passportSeriesNumber = Console.ReadLine();
                Console.Write("Дата выдачи (дд.мм.гггг): ");
                DateTime issueDate = DateTime.Parse(Console.ReadLine());
                Console.Write("Кем выдан: ");
                string issuedBy = Console.ReadLine();
                Console.Write("Место рождения: ");
                string birthPlace = Console.ReadLine();
                DateTime passportReadyDate = currentDate.AddDays(10);
                Console.WriteLine($"Услуга будет оказана: {passportReadyDate:dd.MM.yyyy}");
                break;

            case 2:
                Console.Write("Дата получения штрафа (дд.мм.гггг): ");
                DateTime fineDate = DateTime.Parse(Console.ReadLine());
                Console.Write("Внесённая сумма: ");
                decimal fineAmount = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine($"Услуга будет оказана: {currentDate:dd.MM.yyyy}");
                break;

            case 3:
                Console.Write("Наличие формы № Р21001 (есть/нет): ");
                string formStatus = Console.ReadLine();
                Console.Write("Внесённая сумма госпошлины: ");
                decimal dutyAmount = Convert.ToDecimal(Console.ReadLine());

                if (dutyAmount != 800)
                {
                    Console.WriteLine("Неверная сумма госпошлины! Требуется 800 руб.");
                    return;
                }

                DateTime ipReadyDate = currentDate.AddDays(5);
                Console.WriteLine($"Услуга будет оказана: {ipReadyDate:dd.MM.yyyy}");
                break;

            default:
                Console.WriteLine("Неверный выбор");
                break;
        }
    }
}