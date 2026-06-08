namespace Vehiculos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Barco barquito = new Barco();
            barquito.Arrancar();
            Console.WriteLine(barquito.estado);

            Autobus bondi = new Autobus();
            Console.WriteLine(bondi.cantidadPasajeros);
            bondi.CargarPasajeros();
            Console.WriteLine(bondi.cantidadPasajeros);

        }

        class Vehiculo
        {
            public string modelo;
            public string marca;
            public string color;
            public int anio;
            public string tipo;
            public string estado = "Detenido";
            public string cantidadPasajeros = "El vehículo está vacío";

            public string Arrancar()
            {
                Console.WriteLine("El vehiculo arrancó");
                return this.estado = "Arranque";
            }
            public string Acelerar()
            {
                Console.WriteLine("El vehiculo aceleró");
                return this.estado = "Acelerando";
            }
            public string Frenar()
            {
                Console.WriteLine("El vehiculo frenó");
                return this.estado = "Frenando";
            }
            public string Detener()
            {
                Console.WriteLine("El vehiculo se detuvo");
                return this.estado = "Detenido";
            }

            public string CargarPasajeros()
            {
                Console.WriteLine("Cargando pasajeros...");
                return this.cantidadPasajeros = "El vehículo está lleno";
            }
            public string DescargarPasajeros()
            {
                Console.WriteLine("Descargando pasajeros...");
                return this.cantidadPasajeros = "El vehículo está vacío";
            }

        }

        //Las clases Autobus y Barco heredan de la clase Vehiculo los metodos de arranque y carga de pasajeros.

        class Autobus : Vehiculo
        {
            public int capacidadPasajeros;
            public int numeroPuertas;
            public int numeroAsientos;

        }

        class Barco : Vehiculo
        {
            public int eslora;
            public int manga;



        }
    }
}
