using System;

namespace SingletonExample
{
    public class Authenticator
    {
        private static readonly Lazy<Authenticator> instance =
            new Lazy<Authenticator>(() => new Authenticator());

        protected Authenticator()
        {
            Console.WriteLine("Authenticator made");
        }

        public static Authenticator Instance
        {
            get { return instance.Value; }
        }

        public void Authenticate(string user)
        {
            Console.WriteLine($"User {user} authorized");
        }
    }
}