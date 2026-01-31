using _3_1dars;

namespace _3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyList list = new MyList();


            list.Add(10);
            list.Add(20);
            list.Add(20);
            list.Add(30);
            list.Add(40);


            Console.WriteLine("Boshlang'ich list:");
            list.DisplayElements();


            Console.WriteLine("20 bormi " + list.Contains(20));
            Console.WriteLine("99 bormi " + list.Contains(99));


            Console.WriteLine("20ni indexi: " + list.IndexOf(20));


            Console.WriteLine("2chi indexdagi element: " + list.GetById(2));


            list.Remove(20);
            Console.WriteLine("Remove(20)dan keyin:");
            list.DisplayElements();


            list.RemoveAll(20);
            Console.WriteLine("RemoveAll(20)dan keyin:");
            list.DisplayElements();


            list.RemoveAt(1);
            Console.WriteLine("RemoveAt(1)dan keyin:");
            list.DisplayElements();


            Console.ReadKey();
        }
    }
}
