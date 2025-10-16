using System;

// ======== STRATEGY PATTERN (Оплата) ========

// 1️⃣ Интерфейс стратегии оплаты
public interface IPaymentStrategy
{
    void Pay(double amount);
}

// 2️⃣ Реализации стратегий оплаты

// Оплата банковской картой
public class CreditCardPayment : IPaymentStrategy
{
    private readonly string _cardNumber;
    private readonly string _cardHolder;

    public CreditCardPayment(string cardNumber, string cardHolder)
    {
        _cardNumber = cardNumber;
        _cardHolder = cardHolder;
    }

    public void Pay(double amount)
    {
        Console.WriteLine($"💳 Оплата {amount:F2}$ с карты {_cardHolder}, номер {_cardNumber[..4]}**** прошла успешно.");
    }
}

// Оплата через PayPal
public class PayPalPayment : IPaymentStrategy
{
    private readonly string _email;

    public PayPalPayment(string email)
    {
        _email = email;
    }

    public void Pay(double amount)
    {
        Console.WriteLine($"📧 Оплата {amount:F2}$ через PayPal-аккаунт {_email} выполнена успешно.");
    }
}

// Оплата криптовалютой
public class CryptoPayment : IPaymentStrategy
{
    private readonly string _walletAddress;

    public CryptoPayment(string walletAddress)
    {
        _walletAddress = walletAddress;
    }

    public void Pay(double amount)
    {
        Console.WriteLine($"🪙 Переведено {amount:F4} BTC с кошелька {_walletAddress[..6]}... Успешно!");
    }
}

// 3️⃣ Контекст — хранит текущую стратегию оплаты
public class PaymentContext
{
    private IPaymentStrategy _strategy;

    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public void ProcessPayment(double amount)
    {
        if (_strategy == null)
            throw new InvalidOperationException("Ошибка: стратегия оплаты не выбрана!");

        _strategy.Pay(amount);
    }
}

// 4️⃣ Клиентский код
public static class StrategyDemo
{
    public static void Run()
    {
        var context = new PaymentContext();

        Console.WriteLine("=== СИСТЕМА ОПЛАТЫ (Паттерн 'Стратегия') ===");
        Console.Write("Введите сумму к оплате: ");
        double amount = double.TryParse(Console.ReadLine(), out double sum) ? sum : 0;

        Console.WriteLine("\nВыберите способ оплаты:");
        Console.WriteLine("1 — Банковская карта");
        Console.WriteLine("2 — PayPal");
        Console.WriteLine("3 — Криптовалюта");
        Console.Write("Ваш выбор: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Введите имя держателя карты: ");
                string holder = Console.ReadLine();
                Console.Write("Введите номер карты (только цифры): ");
                string card = Console.ReadLine();
                context.SetStrategy(new CreditCardPayment(card, holder));
                break;

            case "2":
                Console.Write("Введите email PayPal-аккаунта: ");
                string email = Console.ReadLine();
                context.SetStrategy(new PayPalPayment(email));
                break;

            case "3":
                Console.Write("Введите адрес криптокошелька: ");
                string wallet = Console.ReadLine();
                context.SetStrategy(new CryptoPayment(wallet));
                break;

            default:
                Console.WriteLine("Некорректный выбор!");
                return;
        }

        Console.WriteLine();
        context.ProcessPayment(amount);
        Console.WriteLine("\n✅ Оплата завершена.\n");
    }
}
