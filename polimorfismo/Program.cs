using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona();
            Auto auto = new Auto();

            Console.WriteLine("---------------------Persona----------------------");
            Console.WriteLine("CAPTURA DE PERSONA");
            persona.LeerDatos();
            persona.ImprimirDatos();

            Console.WriteLine("\n---------------------Auto----------------------");
            Console.WriteLine("CAPTURA DE AUTO");
            auto.LeerDatos();
            auto.ImprimirDatos();

            Console.ReadKey();
        }
    }
}
