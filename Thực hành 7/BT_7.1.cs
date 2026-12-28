// Bài 7.1 - Bài 1: Shape, Circle, Rectangle, Group
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH7.Bai1
{
    // Đọc dữ liệu từ bàn phím, nhập sai thì nhập lại
    static class Doc
    {
        public static string Chuoi(string nhac)
        {
            Console.Write(nhac);
            string s = Console.ReadLine();
            if (s == null) Environment.Exit(0);
            return s.Trim();
        }
        public static int Nguyen(string nhac, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                if (int.TryParse(Chuoi(nhac), out int v) && v >= min && v <= max) return v;
                Console.WriteLine("Giá trị không hợp lệ, nhập lại.");
            }
        }
        public static double Thuc(string nhac, double min = double.MinValue, double max = double.MaxValue)
        {
            while (true)
            {
                string s = Chuoi(nhac).Replace(',', '.');
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
                Console.WriteLine("Giá trị không hợp lệ, nhập lại.");
            }
        }
    }
}

namespace BTTH7.Bai1
{
    abstract class Shape
    {
        protected double x, y;
        protected string color;
        protected Shape(double x, double y, string color) { this.x = x; this.y = y; this.color = color; }
        public abstract double calPerimeter();
        public abstract double calArea();
        public abstract void scale(double k);
        public void changeColor(string c) => color = c;
        public void move(double dx, double dy) { x += dx; y += dy; }
        public virtual void draw() =>
            Console.WriteLine($"{GetType().Name} tâm ({x},{y}), màu {color}, chu vi {calPerimeter():0.##}, diện tích {calArea():0.##}");
    }
    sealed class Circle : Shape
    {
        private double radius;
        public Circle(double x, double y, string color, double r) : base(x, y, color) { radius = r; }
        public override double calPerimeter() => 2 * Math.PI * radius;
        public override double calArea() => Math.PI * radius * radius;
        public override void scale(double k) => radius *= k;
    }
    sealed class Rectangle : Shape
    {
        private double length, width;
        public Rectangle(double x, double y, string color, double l, double w) : base(x, y, color) { length = l; width = w; }
        public override double calPerimeter() => 2 * (length + width);
        public override double calArea() => length * width;
        public override void scale(double k) { length *= k; width *= k; }
    }
    class Group
    {
        private readonly List<Shape> listOfShape = new List<Shape>();
        public int numOfShape => listOfShape.Count;
        public void addShape(Shape s) => listOfShape.Add(s);
        public void deleteShape(int i) => listOfShape.RemoveAt(i);
        public void draw() { for (int i = 0; i < numOfShape; i++) { Console.Write($"{i}. "); listOfShape[i].draw(); } }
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
            var g = new Group();
            var c = new Circle(0, 0, "đỏ", Doc.Thuc("Bán kính: ", 0));
            g.addShape(c);
            g.addShape(new Rectangle(1, 1, "xanh", Doc.Thuc("Dài: ", 0), Doc.Thuc("Rộng: ", 0)));
            g.draw();
            c.move(2, 3); c.scale(2); c.changeColor("vàng");
            Console.WriteLine("Sau khi di chuyển, phóng to, đổi màu hình tròn:"); g.draw();
            g.deleteShape(Doc.Nguyen("Xóa hình số: ", 0, g.numOfShape - 1));
            g.draw();
        }
    }
}
