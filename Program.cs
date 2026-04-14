namespace Exercise_Ch10_2_2_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //使用了 override
            Student s = new Student();
            Console.WriteLine(s.GetName());
            Person p1 = new Student(); //向上轉型 (Upcasting)
            Console.WriteLine(p1.GetName());

            Console.WriteLine();

            //使用了 new
            Teacher t = new Teacher();
            Console.WriteLine(t.GetName());
            Person p2 = new Teacher(); //向上轉型 (Upcasting)
            Console.WriteLine(p2.GetName());
            Console.WriteLine();        
        }
    }
}
