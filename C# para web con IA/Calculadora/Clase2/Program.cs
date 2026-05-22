namespace Clase2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var obj = new EjConstructor(10, 10);

            var obj2 = new EjConstructor();


            Console.WriteLine(obj.suma());


        }
    }
}
