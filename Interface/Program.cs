using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{

    // 1. Менеджер завдань

    public interface ITask
    {
        void Start();
        void Complete();
        string GetTaskInfo();
    }

    public class WorkTask : ITask
    {
        public string Title { get; set; }
        public bool IsCompleted { get; private set; }

        public WorkTask(string title)
        {
            Title = title;
        }

        public void Start()
        {
            Console.WriteLine($"Робоче завдання '{Title}' розпочато.");
        }

        public void Complete()
        {
            IsCompleted = true;
            Console.WriteLine($"Робоче завдання '{Title}' виконано!");
        }

        public string GetTaskInfo()
        {
            return $"[WorkTask] {Title} — Статус: {(IsCompleted ? "Виконано" : "У процесі")}";
        }
    }

    public class PersonalTask : ITask
    {
        public string Description { get; set; }
        public string Deadline { get; set; }
        public bool IsCompleted { get; private set; }

        public PersonalTask(string description, string deadline)
        {
            Description = description;
            Deadline = deadline;
        }

        public void Start()
        {
            Console.WriteLine($"Особисте завдання '{Description}' розпочато.");
        }

        public void Complete()
        {
            IsCompleted = true;
            Console.WriteLine($"Особисте завдання '{Description}' виконано!");
        }

        public string GetTaskInfo()
        {
            return $"[PersonalTask] {Description}, дедлайн: {Deadline}, статус: {(IsCompleted ? "OK" : "Не виконано")}";
        }
    }

    public class StudyTask : ITask
    {
        public string Subject { get; set; }
        public int Pages { get; set; }
        public bool IsCompleted { get; private set; }

        public StudyTask(string subject, int pages)
        {
            Subject = subject;
            Pages = pages;
        }

        public void Start()
        {
            Console.WriteLine($"Навчальне завдання з предмету '{Subject}' розпочато.");
        }

        public void Complete()
        {
            IsCompleted = true;
            Console.WriteLine($"Навчальне завдання з '{Subject}' виконано!");
        }

        public string GetTaskInfo()
        {
            return $"[StudyTask] {Subject}, сторінок: {Pages}, статус: {(IsCompleted ? "Done" : "Не виконано")}";
        }
    }


    // 2. Музичний програвач

    public interface IPlayable
    {
        void Play();
        void Pause();
        void Stop();
    }

    public interface IRecordable
    {
        void Record();
    }

    public class MusicTrack : IPlayable, IRecordable
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public int DurationSec { get; set; }

        public MusicTrack(string title, string artist, int duration)
        {
            Title = title;
            Artist = artist;
            DurationSec = duration;
        }

        public void Play()
        {
            Console.WriteLine($"Відтворення: {Title} - {Artist}");
        }

        public void Pause()
        {
            Console.WriteLine($"Пауза: {Title}");
        }

        public void Stop()
        {
            Console.WriteLine($"Зупинка треку: {Title}");
        }

        public void Record()
        {
            Console.WriteLine("Почато запис музичного треку...");
        }
    }


    // 3. Електронний пристрій інтернет-магазину

    public interface IProduct
    {
        void DisplayInfo();
    }

    public interface IShoppable
    {
        void AddToCart();
    }

    public class ElectronicDevice : IProduct
    {
        public string Name { get; set; }
        public string Brand { get; set; }
        public double Price { get; set; }

        public ElectronicDevice(string name, string brand, double price)
        {
            Name = name;
            Brand = brand;
            Price = price;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"{Brand} {Name}, ціна: {Price} грн");
        }
    }

    public class Smartphone : ElectronicDevice, IShoppable
    {
        public int CameraMP { get; set; }

        public Smartphone(string name, string brand, double price, int camera)
            : base(name, brand, price)
        {
            CameraMP = camera;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Камера: {CameraMP} MP");
        }

        public void AddToCart()
        {
            Console.WriteLine($"Смартфон '{Name}' додано у кошик!");
        }
    }

    public class Laptop : ElectronicDevice, IShoppable
    {
        public int RAM { get; set; }

        public Laptop(string name, string brand, double price, int ram)
            : base(name, brand, price)
        {
            RAM = ram;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Оперативна пам'ять: {RAM} GB");
        }

        public void AddToCart()
        {
            Console.WriteLine($"Ноутбук '{Name}' додано у кошик!");
        }
    }



    class Program
    {
        static void Main()
        {
            Console.WriteLine(" 1. Менеджер завдань ");
            ITask work = new WorkTask("Написати звіт");
            ITask personal = new PersonalTask("Купити продукти", "Сьогодні");
            ITask study = new StudyTask("Економіка", 25);

            work.Start();
            work.Complete();
            Console.WriteLine(work.GetTaskInfo());

            personal.Start();
            Console.WriteLine(personal.GetTaskInfo());

            study.Start();
            study.Complete();
            Console.WriteLine(study.GetTaskInfo());


            Console.WriteLine("\n2. Музичний програвач ");
            MusicTrack track = new MusicTrack("Shape of You", "Ed Sheeran", 240);
            track.Play();
            track.Pause();
            track.Record();
            track.Stop();


            Console.WriteLine("\n3. Інтернет-магазин пристроїв ");
            Smartphone phone = new Smartphone("Galaxy S24", "Samsung", 32000, 108);
            Laptop laptop = new Laptop("ROG Strix", "ASUS", 54000, 16);

            phone.DisplayInfo();
            phone.AddToCart();

            laptop.DisplayInfo();
            laptop.AddToCart();
        }
    }

}
