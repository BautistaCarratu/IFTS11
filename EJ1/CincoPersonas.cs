using System.Runtime.ConstrainedExecution;

namespace CincoPersonas
{
    //1) hacer una clase en c# que registre los datos de cinco personas como:
    //nombre, apellido, edad, fecha de nacimiento y teléfono.

    internal class Program
    {
        static void Main(string[] args)
        {

            Persona[] personas = new Persona[5];

            for (int i = 0; i < personas.Length; i++)
            {
                string nombrePersona = "";
                string apellidoPersona = "";
                int edadPersona = 0;
                string nacimientoPersona = "";
                string telefonoPersona = "";

                Console.WriteLine("DATOS PERSONA " + (i + 1));

                Console.WriteLine("Ingrese el nombre de la persona:");
                nombrePersona = Console.ReadLine();
                

                Console.WriteLine("Ingrese el apellido de la persona:");
                apellidoPersona = Console.ReadLine();
                

                Console.WriteLine("Ingrese la edad de la persona:");
                edadPersona = int.Parse(Console.ReadLine());
                

                Console.WriteLine("Ingrese la fecha de nacimiento de la persona:");
                nacimientoPersona = Console.ReadLine();
                

                Console.WriteLine("Ingrese el teléfono de la persona:");
                telefonoPersona = Console.ReadLine();

                personas[i] = new Persona(nombrePersona, apellidoPersona, edadPersona, nacimientoPersona, telefonoPersona);

                Console.WriteLine("");

            }

            for (int i = 0; i < personas.Length; i++)
            {
                Console.WriteLine("DATOS PERSONA " + (i + 1));
                personas[i].MostrarDatos();
                Console.WriteLine("");
            }
            


        }
    }
    
    public class Persona
    {
        public string nombre;
        public string apellido;
        public int edad;
        public string fechaNacimiento;
        public string telefono;

        public Persona(string nombrePersona, string apellidoPersona, int edadPersona, string nacimientoPersona, string telefonoPersona)
        {
            this.nombre = nombrePersona;
            this.apellido = apellidoPersona;
            this.edad = edadPersona;
            this.fechaNacimiento = nacimientoPersona;
            this.telefono = telefonoPersona;
        }
        public void MostrarDatos()
        {
            Console.WriteLine("Nombre: " + this.nombre);
            Console.WriteLine("Apellido: " + this.apellido);
            Console.WriteLine("Edad: " + this.edad);
            Console.WriteLine("Fecha de Nacimiento: " + this.fechaNacimiento);
            Console.WriteLine("Teléfono: " + this.telefono);
        }
    }
}