// Bài 9.4 - Bài 4 (dùng namespace motor theo đề)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH9.Bai4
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

namespace BTTH9.Bai4 { static class Demo { static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Run();
        }
        public static void Run() => motor.yamaha.Yamaha.Run(); } }

namespace motor
{
    using BTTH9.Bai4;
    public interface IMotor { void inputInfor(); void displayInfor(); void changeInfor(); }
    public class Motor : IMotor
    {
        protected string code, name;
        protected double capacity;
        protected int num;
        public Motor() { }
        public Motor(string code, string name, double capacity, int num)
        { this.code = code; this.name = name; this.capacity = capacity; this.num = num; }
        public string Code { get => code; set => code = value; }
        public string Name { get => name; set => name = value; }
        public double Capacity { get => capacity; set => capacity = value; }
        public int Num { get => num; set => num = value; }
        public virtual void inputInfor()
        {
            code = Doc.Chuoi("Mã xe: "); name = Doc.Chuoi("Tên loại xe: ");
            capacity = Doc.Thuc("Dung tích xi lanh: ", 0); num = Doc.Nguyen("Số cấp: ", 0, 10);
        }
        public virtual void displayInfor() => Console.Write($"{code}\t{name}\t{capacity} cc\t{num} số");
        public virtual void changeInfor() { Console.WriteLine("Nhập thông tin mới:"); inputInfor(); }
    }
}
namespace motor.yamaha
{
    using BTTH9.Bai4;
    public abstract class XeBaoHanh : Motor
    {
        public int Warranty { get; set; }
        public override void inputInfor() { base.inputInfor(); Warranty = Doc.Nguyen("Bảo hành (tháng): ", 0); }
        public override void displayInfor() { base.displayInfor(); Console.WriteLine($"\tbảo hành {Warranty} tháng"); }
    }
    public class Jupiter : XeBaoHanh { }
    public class Serius : XeBaoHanh { }
    public class Yamaha
    {
        public static void Run()
        {
            var ds = new List<XeBaoHanh>();
            while (true)
            {
                int c = Doc.Nguyen("\n1. Input\n2. Display\n3. Sort\n4. Search\n5. Thoat\nChọn: ", 1, 5);
                if (c == 5) return;
                if (c == 1)
                {
                    ds.Clear();
                    for (int i = 0; i < 6; i++)
                    {
                        Console.WriteLine(i < 3 ? $"Jupiter {i + 1}:" : $"Serius {i - 2}:");
                        XeBaoHanh x = i < 3 ? new Jupiter() : (XeBaoHanh)new Serius();
                        x.inputInfor(); ds.Add(x);
                    }
                }
                if (c == 2) ds.ForEach(x => x.displayInfor());
                if (c == 3)
                {
                    Console.WriteLine("Trước khi sắp xếp:"); ds.ForEach(x => x.displayInfor());
                    ds = ds.OrderBy(x => x.Warranty).ToList();
                    Console.WriteLine("Sau khi sắp xếp:"); ds.ForEach(x => x.displayInfor());
                }
                if (c == 4) ds.FindAll(x => string.Equals(x.Name, "Serius", StringComparison.OrdinalIgnoreCase)).ForEach(x => x.displayInfor());
            }
        }
    }
}
