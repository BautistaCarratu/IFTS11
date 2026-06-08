namespace PLANTEL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Jugador[] jugadores = new Jugador[5];
            jugadores[0] = new Jugador("René", 9, 52);
            jugadores[1] = new Jugador("Robson", 8, 21);
            jugadores[2] = new Jugador("Rhatman", 11, 27);
            jugadores[3] = new Jugador("Farmer", 5, 2);
            jugadores[4] = new Jugador("Burns", 3, 1);

            int Promedio = 0;
            int Goleador = 0;
            int MaxGoles = 0;

            for (int i = 0; i < jugadores.Length; i++)
            {
                if (jugadores[i].goles > MaxGoles)
                {
                    MaxGoles = jugadores[i].goles;
                    Goleador = i;
                }
                Promedio = Promedio + jugadores[i].goles;
            }
            Promedio = Promedio / jugadores.Length;
            Console.WriteLine("El goleador del equipo es " + jugadores[Goleador].nombre + " con " + jugadores[Goleador].goles + " goles");
        }
        
    }
    public class Jugador
    {
        public string nombre;
        public int dorsal;
        public int goles;

        public Jugador()
        {

        }
        public Jugador(string nombre, int dorsal, int goles)
        {
            this.nombre = nombre;
            this.dorsal = dorsal;
            this.goles = goles;
        }

    }
}
