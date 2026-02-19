using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo
{
    internal class Persona
    {
        public string nombre;
        public double altura;
        public int edad;
        public int mesdeNacimiento;

        public void LeerDatos()
        {
            Console.WriteLine("Ingrese el nombre de la persona: ");
            nombre = Console.ReadLine();
            Console.WriteLine("Ingrese la edad de la persona: ");
            edad = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura de la persona: ");
            altura = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el mes de nacimiento: ");
            int l = int.Parse(Console.ReadLine());
            mesdeNacimiento = l;
        }
        public void ImprimirDatos()
        {
            string signo = "";

            switch (mesdeNacimiento)
            {

                case 1: signo = "Capricornio / Acuario";
                break;
                case 2: signo = "Acuario / Piscis"; 
                break;
                case 3: signo = "Piscis / Aries"; 
                break;
                case 4: signo = "Aries / Tauro"; 
                break;
                case 5: signo = "Tauro / Géminis"; 
                break;
                case 6: signo = "Géminis / Cáncer"; 
                break;
                case 7: signo = "Cáncer / Leo"; 
                break;
                case 8: signo = "Leo / Virgo"; 
                break;
                case 9: signo = "Virgo / Libra"; 
                break;
                case 10: signo = "Libra / Escorpio"; 
                break;
                case 11: signo = "Escorpio / Sagitario"; 
                break;
                case 12: signo = "Sagitario / Capricornio"; 
                break;
            }

            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Edad: " + edad);
            Console.WriteLine("Altura: " + altura);
            Console.WriteLine("Mes de Nacimiento: " + mesdeNacimiento);
            Console.WriteLine("Signo sodiacal: " + signo);
        }
    }
}
