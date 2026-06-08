namespace ARREGLOS2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int lineaMayorCap = 0;
            int mayorCap = 0;
            int sumaCap = 0;
            int asientosLibres = 0;
            int lineaMayorAsientosLibres = 0;

            Colectivo[] colectivos = new Colectivo[4];
            colectivos[0] = new Colectivo(1, 25, 15);
            colectivos[1] = new Colectivo(2, 30, 19);
            colectivos[2] = new Colectivo(3, 20, 20);
            colectivos[3] = new Colectivo(4, 50, 30);

            foreach (Colectivo colectivo in colectivos)
            {
                if (colectivo.capMax > mayorCap)
                {
                    mayorCap = colectivo.capMax;
                    lineaMayorCap = colectivo.linea;
                }
                if(colectivo.capMax - colectivo.pasajerosActuales > asientosLibres)
                {
                    asientosLibres = colectivo.capMax - colectivo.pasajerosActuales;
                    lineaMayorAsientosLibres = colectivo.linea;
                }
                sumaCap += colectivo.pasajerosActuales;
            }
            Console.WriteLine("La sumatoria de pasajeros en la flota es de "+ sumaCap + " pasajeros");
            Console.WriteLine("La linea con mayor capacidad es la linea " + lineaMayorCap + " con una capacidad de " + mayorCap + " pasajeros");
            Console.WriteLine("La linea con mayor cantidad de asientos libres es la linea " + lineaMayorAsientosLibres + " con " + asientosLibres + " asientos libres");

        }
    }

    public class Colectivo
    {
        public int linea;
        public int capMax;
        public int pasajerosActuales;

        public Colectivo() 
        { 
        
        }
        public Colectivo(int linea, int capMax, int pasajerosActuales)
        {
            this.linea = linea;
            this.capMax = capMax;
            this.pasajerosActuales = pasajerosActuales;
        }

    }
}
