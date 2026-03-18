using System;

namespace SingletonExample
{
    public class AdvancedAuthenticator : Authenticator
    {
        protected AdvancedAuthenticator() : base()
        {
            Console.WriteLine("AdvancedAuthenticator made");
        }

        public void AdvancedAuthenticate(string user)
        {
            Console.WriteLine($"User {user} completed advanced authentification");
        }
    }
}