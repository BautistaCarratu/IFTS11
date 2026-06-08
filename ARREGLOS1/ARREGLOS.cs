namespace ARREGLOS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool programa = true;

            do
            {

                Console.WriteLine("ingresar un número del 1 al 4 para elegir el ejercicio a ejecutar, o 0 para salir");

                Console.WriteLine("1 - Temperaturas");
                Console.WriteLine("2 - Ventas");
                Console.WriteLine("3 - Calificaciones");
                Console.WriteLine("4 - Nombres");
                switch (Console.ReadLine())
                {
                    case "1":
                        Temperaturas();
                        break;
                    case "2":
                        Ventas();
                        break;
                    case "3":
                        Calificaciones();
                        break;
                    case "4":
                        Nombres();
                        break;
                    case "0":
                        programa = false;
                        break;
                    default:
                        Console.WriteLine("Opción no válida, ingrese un número del 0 al 4");
                        break;
                }



            } while(programa);

            


        }


        // TEMPERATURAS
        static void Temperaturas()
        {
            Console.WriteLine("EJERCICIO TEMPERATURAS");

            double[] temperaturas = new double[7];
            double promedio = 0;
            for (int i = 0; i < temperaturas.Length; i++)
            {
                Console.WriteLine("Ingrese la temperatura del día " + (i + 1) + ":");
                temperaturas[i] = Convert.ToDouble(Console.ReadLine());
                promedio = promedio + temperaturas[i];
            }

            promedio = promedio / temperaturas.Length;
            Console.WriteLine("El promedio de las temperaturas es de " + promedio);
            Console.WriteLine("_______________________________________");
        }

        // VENTAS 
        static void Ventas()
        {
            Console.WriteLine("EJERCICIO VENTAS");

            int[] ventasDia = new int[10];
            int mayorVenta = 0;
            for (int i = 0; i < ventasDia.Length; i++)
            {
                Console.WriteLine("Ingrese las ventas del día (" + (i + 1) + "/10): ");
                ventasDia[i] = Convert.ToInt32(Console.ReadLine());
                if (ventasDia[i] > mayorVenta)
                {
                    mayorVenta = ventasDia[i];
                }
            }
            Console.WriteLine("La mayor venta del dia fue de $" + mayorVenta);
            Console.WriteLine("_______________________________________");

        }



        // CALIFICACIONES
        static void Calificaciones()
        {
            int[] notas = new int[23];
            int aprobados = 0;
            int desaprobados = 0;

            for (int i = 0; i < notas.Length; i++)
            {
                Console.WriteLine("Ingrese la nota del alumno " + (i + 1) + ": ");
                notas[i] = Convert.ToInt32(Console.ReadLine());
                if (notas[i] >= 6)
                {
                    aprobados++;
                }
                else
                {
                    desaprobados++;
                }
            }
            Console.WriteLine("Cantidad de alumnos aprobados: " + aprobados);
            Console.WriteLine("Cantidad de alumnos desaprobados: " + desaprobados);

        }

        //NOMBRES
        static void Nombres()
        {
            string[] alumnos = new string[5];
            Console.WriteLine("Ingrese el nombre del alumno a buscar: ");
            string alumnoEspecifico = Console.ReadLine();
            bool alumnoEncontrado = false;

            alumnos[0] = "Juan";
            alumnos[1] = "Pablo";
            alumnos[2] = "Maria";
            alumnos[3] = "Sofia";
            alumnos[4] = "Lucia";

            foreach (string a in alumnos)
            {
                if (a == alumnoEspecifico)
                {
                    alumnoEncontrado = true;
                }

            }
            if (alumnoEncontrado == true)
            {
                Console.WriteLine("Alumno Encontrado");
            }
            else
            {
                Console.WriteLine("Alumno No Encontrado");
            }
        }
    }
}
