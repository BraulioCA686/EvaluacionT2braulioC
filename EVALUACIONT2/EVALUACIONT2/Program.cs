using EVALUACIONT2;
using System;

namespace ArbolEmpleados
{
    class Program
    {
        static void Main(string[] args)
        {
            ArbolBBP arbolEmpleados = new ArbolBBP();


            arbolEmpleados.Agrega(new Empleado(3689, "Carlos", 5));
            arbolEmpleados.Agrega(new Empleado(2378, "Maria", 3));
            arbolEmpleados.Agrega(new Empleado(4975, "Jose", 7));
            arbolEmpleados.Agrega(new Empleado(8162, "Lucia", 10));
            arbolEmpleados.Agrega(new Empleado(4763, "Pedro", 2));
            arbolEmpleados.Agrega(new Empleado(5915, "Ana", 8));
            arbolEmpleados.Agrega(new Empleado(1584, "Miguel", 1));
            arbolEmpleados.Agrega(new Empleado(5861, "Rosa", 6));

            int opcion;
            do
            {
                Console.WriteLine("\n===== MENU ======");
                Console.WriteLine("1) Agregar");
                Console.WriteLine("2) Lista 1 InOrden");
                Console.WriteLine("3) Lista 2 PosOrden");
                Console.WriteLine("4) Mayores de Cierta Antiguedad");
                Console.WriteLine("5) Penultimo");
                Console.WriteLine("9) Fin");
                Console.Write("Ingrese opcion:     ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Codigo:  ");
                        int codigo= int.Parse(Console.ReadLine());

                        Console.WriteLine("Nombre:  ");
                        string nombre = Console.ReadLine();

                        Console.Write("Antiguedad:   ");
                        int antiguedad= int.Parse(Console.ReadLine());

                        Empleado nuevo= new Empleado(codigo,nombre, antiguedad);

                        arbolEmpleados.Agrega(nuevo);

                        Console.WriteLine("Empleado Agregado");
                        break;

                        case 2:

                        arbolEmpleados.MuestraInCodigo();
                        break;

                        case 3:
                        
                        arbolEmpleados.MuestraPosAntiguedad();
                        break;

                        case 4:

                        Console.Write("Ingrese Antiguedad:  ");
                        int ant = int.Parse(Console.ReadLine());

                        int cantidad = arbolEmpleados.MayoresA(ant);

                        Console.WriteLine($"Cantidad mayores a {ant}   {cantidad}");
                        break;

                        case 5:

                        Console.WriteLine("\n Penultimo empleado:");
                        Console.WriteLine(arbolEmpleados.Penultimo());
                        break;

                        case 9:

                        Console.WriteLine("Fin del Programa");
                        break;

                        default:
                        Console.WriteLine("Opcion Incorrecta");
                        break;

                }

            } while (opcion != 9);
        }
    }
}
