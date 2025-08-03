namespace LINQ2_D.Z_10._07._25
{


    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string[] страны1 = { "Германия", "Франция", "Италия", "Испания", "Польша", "Канада" };
            string[] страны2 = { "Италия", "Канада", "США", "Бразилия", "Франция" };

            Console.WriteLine("====== ЗАДАНИЕ 1: СТРАНЫ ======\n");

            foreach (var страна in CountriesOperations.Разница(страны1, страны2))
                Console.WriteLine("- " + страна);

            Console.WriteLine();

            foreach (var страна in CountriesOperations.Пересечение(страны1, страны2))
                Console.WriteLine("- " + страна);

            Console.WriteLine();

            foreach (var страна in CountriesOperations.Объединение(страны1, страны2))
                Console.WriteLine("- " + страна);

            Console.WriteLine();

            foreach (var страна in CountriesOperations.Уникальные(страны1))
                Console.WriteLine("- " + страна);

            // Устройства

            var устройства1 = new List<Device>
        {
            new Device { Название = "Смартфон A1", Производитель = "Samsung", Стоимость = 35000 },
            new Device { Название = "Планшет T1", Производитель = "Lenovo", Стоимость = 20000 },
            new Device { Название = "Ноутбук X1", Производитель = "HP", Стоимость = 60000 }
        };

            var устройства2 = new List<Device>
        {
            new Device { Название = "Монитор Z1", Производитель = "Samsung", Стоимость = 15000 },
            new Device { Название = "Ноутбук G3", Производитель = "Dell", Стоимость = 55000 },
            new Device { Название = "Планшет M10", Производитель = "Huawei", Стоимость = 18000 }
        };

            Console.WriteLine("\n====== ЗАДАНИЕ 2: УСТРОЙСТВА ======\n");


            // Разница: устройства из первого, производители которых не встречаются во втором
            Console.WriteLine("1. Разница (устройства из ПЕРВОГО массива, производители отсутствуют во ВТОРОМ):");
            foreach (var устр in DeviceOperations.Разница(устройства1, устройства2))
                Console.WriteLine("   - " + устр);

            // Пересечение: устройства из первого, производители которых есть во втором
            Console.WriteLine("\n2. Пересечение (устройства из ПЕРВОГО массива, производители есть во ВТОРОМ):");
            foreach (var устр in DeviceOperations.Пересечение(устройства1, устройства2))
                Console.WriteLine("   - " + устр);

            // Объединение: устройства из обоих массивов без дубликатов по производителю
            Console.WriteLine("\n3. Объединение (по производителю, без повторов):");
            foreach (var устр in DeviceOperations.Объединение(устройства1, устройства2))
                Console.WriteLine("   - " + устр);


            Console.WriteLine("\n===== ЗАДАНИЕ 3: ТЕЛЕФОНЫ И АГРЕГАТНЫЕ ОПЕРАЦИИ =====\n");
            Console.WriteLine();

            var телефоны = new List<Phone>
{
    new Phone { Название = "Galaxy S10", Производитель = "Samsung", Цена = 550, ДатаВыпуска = new DateTime(2019, 3, 1) },
    new Phone { Название = "iPhone 11", Производитель = "Apple", Цена = 700, ДатаВыпуска = new DateTime(2019, 9, 20) },
    new Phone { Название = "Pixel 5", Производитель = "Google", Цена = 699, ДатаВыпуска = new DateTime(2020, 10, 15) },
    new Phone { Название = "Redmi Note 10", Производитель = "Xiaomi", Цена = 199, ДатаВыпуска = new DateTime(2021, 3, 4) },
    new Phone { Название = "Galaxy A52", Производитель = "Samsung", Цена = 400, ДатаВыпуска = new DateTime(2021, 3, 17) },
    new Phone { Название = "iPhone SE", Производитель = "Apple", Цена = 399, ДатаВыпуска = new DateTime(2020, 4, 24) }
};

            // Количество всех телефонов
            Console.WriteLine("1. Общее количество телефонов: " + телефоны.Count());

            // Количество телефонов с ценой больше 100
            Console.WriteLine("2. Телефоны с ценой > 100: " + телефоны.Count(p => p.Цена > 100));

            // Количество телефонов в диапазоне от 400 до 700
            Console.WriteLine("3. Телефоны с ценой от 400 до 700: " + телефоны.Count(p => p.Цена >= 400 && p.Цена <= 700));

            // Количество телефонов конкретного производителя (например, Samsung)
            string производитель = "Samsung";
            Console.WriteLine($"4. Телефоны производителя {производитель}: " +
                телефоны.Count(p => p.Производитель == производитель));

            // Телефон с минимальной ценой
            var мин = телефоны.OrderBy(p => p.Цена).First();
            Console.WriteLine("5. Телефон с минимальной ценой: " + мин);

            // Телефон с максимальной ценой
            var макс = телефоны.OrderByDescending(p => p.Цена).First();
            Console.WriteLine("6. Телефон с максимальной ценой: " + макс);

            // Самый старый телефон
            var старый = телефоны.OrderBy(p => p.ДатаВыпуска).First();
            Console.WriteLine("7. Самый старый телефон: " + старый);

            // Самый свежий телефон
            var свежий = телефоны.OrderByDescending(p => p.ДатаВыпуска).First();
            Console.WriteLine("8. Самый свежий телефон: " + свежий);

            // Средняя цена
            Console.WriteLine("9. Средняя цена телефона: " + Math.Round(телефоны.Average(p => p.Цена), 2) + " грн.");


            Console.WriteLine("\n===== ЗАДАНИЕ 4: ДОПОЛНИТЕЛЬНЫЙ АНАЛИЗ =====\n");
            Console.WriteLine();

            // 1. Пять самых дорогих телефонов
            Console.WriteLine("1. Пять самых дорогих телефонов:");
            var топДорогих = телефоны.OrderByDescending(p => p.Цена).Take(5);
            foreach (var phone in топДорогих)
                Console.WriteLine("   - " + phone);

            // 2. Пять самых дешевых телефонов
            Console.WriteLine("\n2. Пять самых дешевых телефонов:");
            var топДешевых = телефоны.OrderBy(p => p.Цена).Take(5);
            foreach (var phone in топДешевых)
                Console.WriteLine("   - " + phone);

            // 3. Три самых старых телефона
            Console.WriteLine("\n3. Три самых старых телефона:");
            var топСтарых = телефоны.OrderBy(p => p.ДатаВыпуска).Take(3);
            foreach (var phone in топСтарых)
                Console.WriteLine("   - " + phone);

            // 4. Три самых новых телефона:
            Console.WriteLine("\n4. Три самых новых телефона:");
            var топНовых = телефоны.OrderByDescending(p => p.ДатаВыпуска).Take(3);
            foreach (var phone in топНовых)
                Console.WriteLine("   - " + phone);

            Console.WriteLine("\n===== ЗАДАНИЕ 5: СТАТИСТИКА =====\n");
            Console.WriteLine();

            // 1. Статистика по производителям
            Console.WriteLine("1. Количество телефонов по производителям:");
            var поПроизводителям = телефоны
                .GroupBy(p => p.Производитель)
                .OrderByDescending(g => g.Count());

            foreach (var группа in поПроизводителям)
                Console.WriteLine($"   - {группа.Key}: {группа.Count()}");

            // 2. Статистика по моделям (названию телефона)
            Console.WriteLine("\n2. Количество телефонов по моделям:");
            var поМоделям = телефоны
                .GroupBy(p => p.Название)
                .OrderByDescending(g => g.Count());

            foreach (var модель in поМоделям)
                Console.WriteLine($"   - {модель.Key}: {модель.Count()}");

            // 3. Статистика по годам выпуска
            Console.WriteLine("\n3. Количество телефонов по годам выпуска:");
            var поГодам = телефоны
                .GroupBy(p => p.ДатаВыпуска.Year)
                .OrderByDescending(g => g.Key);

            foreach (var год in поГодам)
                Console.WriteLine($"   - {год.Key}: {год.Count()}");

            Console.WriteLine("\n========================================\n");
        }
    }
}
