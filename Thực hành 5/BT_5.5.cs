// Bài 5.5 - Bài 5: Person, Player, Coach, Team
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BTTH5.Bai5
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

namespace BTTH5.Bai5
{
    class Person
    {
        public string name, nationality;
        public int age;
        public Person(string name, int age, string nationality) { this.name = name; this.age = age; this.nationality = nationality; }
        public virtual void display() => Console.Write($"{name}, {age} tuổi, {nationality}");
    }
    class Player : Person
    {
        public int number;
        public string position;
        public Team team;
        public Player(string name, int age, string nat, int number, string position) : base(name, age, nat)
        { this.number = number; this.position = position; }
        public override void display() { base.display(); Console.WriteLine($", số áo {number}, {position}, đội {team?.name}"); }
    }
    class Coach : Person
    {
        public int year;
        public Coach(string name, int age, string nat, int year) : base(name, age, nat) { this.year = year; }
        public override void display() { base.display(); Console.WriteLine($", {year} năm làm HLV"); }
    }
    class Team
    {
        public string name;
        public List<Player> listOfPlayer = new List<Player>();
        public Coach coach;
        public Team(string name, Coach coach) { this.name = name; this.coach = coach; }
        public void Add(Player p) { p.team?.listOfPlayer.Remove(p); p.team = this; listOfPlayer.Add(p); }
        public void display()
        {
            Console.WriteLine($"Đội: {name}");
            Console.Write("HLV: "); coach.display();
            foreach (var p in listOfPlayer) p.display();
        }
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
            var coach = new Coach(Doc.Chuoi("Tên HLV: "), Doc.Nguyen("Tuổi: ", 18, 90), Doc.Chuoi("Quốc tịch: "), Doc.Nguyen("Số năm làm HLV: ", 0, 70));
            var team = new Team(Doc.Chuoi("Tên đội: "), coach);
            int n = Doc.Nguyen("Số cầu thủ: ", 0, 50);
            for (int i = 0; i < n; i++)
                team.Add(new Player(Doc.Chuoi("Tên: "), Doc.Nguyen("Tuổi: ", 10, 60), Doc.Chuoi("Quốc tịch: "),
                                    Doc.Nguyen("Số áo: ", 1, 99), Doc.Chuoi("Vị trí: ")));
            team.display();
        }
    }
}
