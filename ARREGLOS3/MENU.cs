using System;

namespace MENU
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            bool ingresoRealizado = false;
            Persona[] personas = null; 
            do
            {
                Console.WriteLine("-----------MENU----------");
                Console.WriteLine("1- Ingresar personas");
                Console.WriteLine("2- Listar personas");
                Console.WriteLine("3- Salir");
                Console.WriteLine("");
                Console.WriteLine("Ingrese el numero correspondiente a la opción: ");

                
                opcion= int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        
                        personas = Ingreso();
                        ingresoRealizado = true;
                        break;

                    case 2:
                        
                        if (ingresoRealizado == false || personas == null)
                        {
                            
                            Console.WriteLine("No hay datos para mostrar, haga el ingreso primero.");
                            Console.WriteLine("------------------------");
                        }
                        else
                        {
                            
                            Listar(personas);
                        }
                        break;

                    case 3:
                        
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.WriteLine("------------------------");
                        break;
                }
            } while (opcion != 3);
        }

        static Persona[] Ingreso()
        {
            int cantidadPersonas = 0;
            bool cantidadValida = false;

            do
            {
                Console.WriteLine("-----------INGRESO DE PERSONAS----------");
                Console.WriteLine("Cuántas personas desea ingresar?");
                cantidadPersonas = int.Parse(Console.ReadLine());

                if (cantidadPersonas>0)
                {
                    cantidadValida = true;
                }
                else
                {
                    Console.WriteLine("Cantidad no válida. Debe ser un número mayor a 0.");
                    Console.WriteLine("");
                    Console.WriteLine("------------------------");
                }
            } while (cantidadValida == false);

            
            Persona[] personas = new Persona[cantidadPersonas];

            
            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.WriteLine($"Ingrese el nombre de la persona {i + 1}:");
                string nombre = Console.ReadLine();

                Console.WriteLine($"Ingrese el apellido de la persona {i + 1}:");
                string apellido = Console.ReadLine();

                Console.WriteLine($"Ingrese la edad de la persona {i + 1}:");
                int edad = int.Parse(Console.ReadLine());

                Console.WriteLine("");
                personas[i] = new Persona(nombre, apellido, edad);
            }

            return personas;
        }

        static void Listar(Persona[] personas)
        {
            Console.WriteLine("-----------LISTADO DE PERSONAS----------");

            
            for (int i = 0; i < personas.Length; i++)
            {
                Console.WriteLine($"Persona {i + 1}: {personas[i].nombre} {personas[i].apellido} | Edad: {personas[i].edad}");
                
            }
            Console.WriteLine("----------------------------------------");
        }
    }

    public class Persona
    {
      
        public string nombre;
        public string apellido;
        public int edad;

        public Persona()
        {

        }

        
        public Persona(string nombre, string apellido, int edad)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.edad = edad;
        }
    }
}