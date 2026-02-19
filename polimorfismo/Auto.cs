using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo
{
    internal class Auto
    {
        public string marca;
        public int modelo;
        public string tipodeCarro;
        public string color;

        public void LeerDatos()
        {
            Console.WriteLine("Ingrese la marca del auto: ");
            marca = Console.ReadLine();
            Console.WriteLine("Ingrese el modelo del auto: ");
            modelo = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el tipo de carro: ");
            tipodeCarro = Console.ReadLine();
            Console.WriteLine("Ingrese el color del auto: ");
            color = Console.ReadLine();
        }

        public void ImprimirDatos()
        {
            int pasajeros = 0;

            switch (tipodeCarro.ToLower())
            {
                case "sedan": pasajeros = 4; 
                break;
                case "suv": pasajeros = 7; 
                break;
                case "deportivo": pasajeros = 2; 
                break;
                case "camioneta": pasajeros = 5; 
                break;
                default: pasajeros = 4; 
                break;
            }
            Console.WriteLine("Marca: " + marca);
            Console.WriteLine("Modelo: " + modelo);
            Console.WriteLine("Tipo de carro: " + tipodeCarro);
            Console.WriteLine("Color: " + color);
            Console.WriteLine("Cuantos personas caben: " + pasajeros);
        }
    }
}
