class Program{
    static void ConvertFromCelsius(double C){
        double F = (C * 9 / 5) + 32;
        double K = C + 273.15;

        Console.WriteLine($"Фаренгейт: {F:F2} °F\nКельвин: {K:F2} K");
    }

    static void ConvertFromFahrenheit(double F){
        double C = (F - 32) * 5 / 9;
        double K = C + 273.15;

        Console.WriteLine($"Цельсия: {C:F2} °C\nКельвин: {K:F2} K");
    }

    static void ConvertFromKelvin(double K){
        double C = K - 273.15;
        double F = (C * 9 / 5) + 32;

        Console.WriteLine($"Цельсия: {C:F2} °C\nФаренгейт: {F:F2} °F");
    }

    static void Main(){
        Console.WriteLine("=== Вас приветствует приложение Конвертер температур ===");

        Console.Write("Введите единицу измерения температуры, которую хотете ввести:\n1. Цельсий\n2. Фаренгейт\n3. Кельвин\nВведите номер опции(1-3): ");
        int UnitMeasurement = int.Parse(Console.ReadLine());

        Console.Write("Введите значение температуры: ");
        double TemperatureValue = Convert.ToDouble(Console.ReadLine());

        switch (UnitMeasurement){
            case 1:
                ConvertFromCelsius(TemperatureValue);
                break;
            case 2:
                ConvertFromFahrenheit(TemperatureValue);
                break;
            case 3:
                ConvertFromKelvin(TemperatureValue);
                break;
            default:
                Console.WriteLine("Неверный вывод");
                break;
        }
    }
}