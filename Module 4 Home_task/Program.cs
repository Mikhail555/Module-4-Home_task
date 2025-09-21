using System;
using System.Collections.Generic;

public interface IVehicle
{
    void Drive();
    void Refuel();
}

// Классы тс 
public class Car : IVehicle
{
    string Brand, Model, Fuel;
    public Car(string brand, string model, string fuel) => (Brand, Model, Fuel) = (brand, model, fuel);
    public void Drive() => Console.WriteLine($"🚗 {Brand} {Model} едет ({Fuel}).");
    public void Refuel() => Console.WriteLine($"⛽ Машина {Brand} заправлена ({Fuel}).");
}

public class Motorcycle : IVehicle
{
    string Type; int Engine;
    public Motorcycle(string type, int engine) => (Type, Engine) = (type, engine);
    public void Drive() => Console.WriteLine($"🏍️ {Type}-мотоцикл ({Engine}cc) едет.");
    public void Refuel() => Console.WriteLine($"⛽ {Type}-мотоцикл заправлен.");
}

public class Truck : IVehicle
{
    int Capacity, Axles;
    public Truck(int capacity, int axles) => (Capacity, Axles) = (capacity, axles);
    public void Drive() => Console.WriteLine($"🚚 Грузовик {Capacity} кг, {Axles} осей.");
    public void Refuel() => Console.WriteLine($"⛽ Грузовик заправлен.");
}

public class Bus : IVehicle
{
    int Seats; string Route;
    public Bus(int seats, string route) => (Seats, Route) = (seats, route);
    public void Drive() => Console.WriteLine($"🚌 Автобус {Seats} мест, маршрут {Route}.");
    public void Refuel() => Console.WriteLine($"⛽ Автобус {Route} заправлен.");
}

// Абстракт завод
public abstract class VehicleFactory
{
    public abstract IVehicle Create();
}

// Конкретные заводы
public class CarFactory : VehicleFactory
{
    string b, m, f;
    public CarFactory(string b, string m, string f) => (this.b, this.m, this.f) = (b, m, f);
    public override IVehicle Create() => new Car(b, m, f);
}

public class MotorcycleFactory : VehicleFactory
{
    string t; int e;
    public MotorcycleFactory(string t, int e) => (this.t, this.e) = (t, e);
    public override IVehicle Create() => new Motorcycle(t, e);
}

public class TruckFactory : VehicleFactory
{
    int c, a;
    public TruckFactory(int c, int a) => (this.c, this.a) = (c, a);
    public override IVehicle Create() => new Truck(c, a);
}

public class BusFactory : VehicleFactory
{
    int s; string r;
    public BusFactory(int s, string r) => (this.s, this.r) = (s, r);
    public override IVehicle Create() => new Bus(s, r);
}

// Тестирую
class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите транспорт: car / moto / truck / bus");
        string type = Console.ReadLine()?.ToLower();

        VehicleFactory factory = type switch
        {
            "car" => new CarFactory("Toyota", "Camry", "Бензин"),
            "moto" => new MotorcycleFactory("Спортивный", 600),
            "truck" => new TruckFactory(10000, 4),
            "bus" => new BusFactory(40, "Маршрут №5"),
            _ => null
        };

        if (factory == null) { Console.WriteLine("❌ Неизвестный транспорт"); return; }

        IVehicle v = factory.Create();
        v.Drive();
        v.Refuel();
    }
}



// Вывод

// Использую IVehicle для всех тс

// Каждый тип транспорта имеет свою реализацию

// Есть абстрактная фабрика VehicleFactory и конкретные фабрики для каждого типа

// Легко добавить новый тс допустим авобусы, самокаты и тд

// При запуске пользователь может выбрать транспорт и задать параметры через консоль