// Bài 9.1 - Bài 1: Creature, Dolphin, Eagle
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH9.Bai1
{
    interface ICanSwim { void swim(); void dive(); }
    interface ICanFly { void fly(); void soar(); }
    abstract class Creature
    {
        protected int age;
        protected string color;
        protected Creature(int age, string color) { this.age = age; this.color = color; }
        public abstract string getRace();
        public virtual void display() => Console.Write($"{getRace()}, {age} tuổi, màu {color}");
    }
    class Dolphin : Creature, ICanSwim
    {
        private double weight;
        private int number;
        public Dolphin(int age, string color, double weight, int number) : base(age, color) { this.weight = weight; this.number = number; }
        public override string getRace() => "Cá heo";
        public override void display() { base.display(); Console.WriteLine($", nặng {weight} kg, số lượng loài {number}"); }
        public void swim() => Console.WriteLine("Đang bơi");
        public void dive() => Console.WriteLine("Đang lặn");
    }
    class Eagle : Creature, ICanFly
    {
        private double lengthOfWing;
        private int number;
        public Eagle(int age, string color, double wing, int number) : base(age, color) { lengthOfWing = wing; this.number = number; }
        public override string getRace() => "Đại bàng";
        public override void display() { base.display(); Console.WriteLine($", sải cánh {lengthOfWing} m, số lượng loài {number}"); }
        public void fly() => Console.WriteLine("Đang bay");
        public void soar() => Console.WriteLine("Đang lượn");
    }
    static class Demo
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }

        public static void Run()
        {
            Creature[] ds = { new Dolphin(5, "xám", 150, 40), new Eagle(3, "nâu", 2.1, 60) };
            foreach (var c in ds)
            {
                c.display();
                if (c is ICanSwim s) { s.swim(); s.dive(); }
                if (c is ICanFly f) { f.fly(); f.soar(); }
            }
        }
    }
}
