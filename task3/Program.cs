using System;

namespace SingletonExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Authenticator a1 = Authenticator.Instance;
            Authenticator a2 = Authenticator.Instance;

            a1.Authenticate("Ivan");

            Console.WriteLine("Same object in memory?");
            Console.WriteLine(object.ReferenceEquals(a1, a2));


            Console.WriteLine("Program finished it's job");
        }
    }
}