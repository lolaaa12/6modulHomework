using System;
using System.Collections.Generic;



//  Интерфейс наблюдателя
public interface IObserver
{
    void Update(string currency, double rate);
}

// 2️ Интерфейс субъекта 
public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify();
}

// 3️ Класс субъекта — обмен валют
public class CurrencyExchange : ISubject
{
    private readonly List<IObserver> _observers = new();
    private readonly Dictionary<string, double> _rates = new();

    public void Attach(IObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void SetRate(string currency, double rate)
    {
        _rates[currency] = rate;
        Console.WriteLine($"\n Изменился курс валюты {currency}: {rate}");
        Notify();
    }

    public Dictionary<string, double> GetRates() => new(_rates);

    public void Notify()
    {
        foreach (var observer in _observers)
        {
            foreach (var kvp in _rates)
                observer.Update(kvp.Key, kvp.Value);
        }
    }
}

// 4️ Реализации наблюдателей

// Наблюдатель для простого вывода на экран
public class ConsoleDisplay : IObserver
{
    public void Update(string currency, double rate)
    {
        Console.WriteLine($"[Консоль] {currency}: {rate}");
    }
}

// Наблюдатель, который фиксирует историю изменений
public class StatisticsDisplay : IObserver
{
    private readonly Dictionary<string, List<double>> _history = new();

    public void Update(string currency, double rate)
    {
        if (!_history.ContainsKey(currency))
            _history[currency] = new List<double>();

        _history[currency].Add(rate);

        Console.WriteLine($"[Статистика] {currency}: средний курс = {GetAverage(currency):F2}");
    }

    private double GetAverage(string currency)
    {
        var list = _history[currency];
        double sum = 0;
        foreach (var r in list)
            sum += r;
        return sum / list.Count;
    }
}

// Наблюдатель, который реагирует на большие изменения курса
public class AlertDisplay : IObserver
{
    private readonly Dictionary<string, double> _lastRates = new();

    public void Update(string currency, double rate)
    {
        if (_lastRates.ContainsKey(currency))
        {
            double diff = rate - _lastRates[currency];
            if (Math.Abs(diff) > 1.0)
            {
                string sign = diff > 0 ? " вырос" : " упал";
                Console.WriteLine($" [Оповещение] Курс {currency} {sign} на {Math.Abs(diff):F2}");
            }
        }
        _lastRates[currency] = rate;
    }
}

// 5️ Клиентский код
public static class ObserverDemo
{
    public static void Run()
    {
        var exchange = new CurrencyExchange();

        var consoleDisplay = new ConsoleDisplay();
        var statsDisplay = new StatisticsDisplay();
        var alertDisplay = new AlertDisplay();

        // Добавляем наблюдателей
        exchange.Attach(consoleDisplay);
        exchange.Attach(statsDisplay);
        exchange.Attach(alertDisplay);

        Console.WriteLine("=СИСТЕМА КУРСОВ ВАЛЮТ (Паттерн 'Наблюдатель') =");
        Console.WriteLine("Введите 'exit' чтобы выйти.");

        while (true)
        {
            Console.Write("\nВведите валюту (например USD): ");
            string currency = Console.ReadLine()?.ToUpper();
            if (currency == "EXIT")
                break;

            Console.Write($"Введите новый курс {currency}: ");
            if (!double.TryParse(Console.ReadLine(), out double rate))
            {
                Console.WriteLine("Некорректный ввод!");
                continue;
            }

            exchange.SetRate(currency, rate);
        }

        Console.WriteLine("\n Завершено. Спасибо за использование системы!");
    }
}
