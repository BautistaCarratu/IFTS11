namespace Facturacion_Infra
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InstanciaVirtual instancia = new InstanciaVirtual("Instancia1", 10, 1599.99);
            AlmacenamientoS3 almacenamiento = new AlmacenamientoS3("Almacenamiento1", 0, 50);

            instancia.CalcularCosto();
            almacenamiento.CalcularCosto();
        }
    }

    public class ServicioCloud
    {
        public string nombre;
        public int horasUso;

        public ServicioCloud(string nombre, int horasUso)
        {
            this.nombre = nombre;
            this.horasUso = horasUso;
        }

        public virtual void CalcularCosto()
        {

        }
    }

    public class InstanciaVirtual : ServicioCloud
    {
        public double tarifaFija = 1599.99;
        public InstanciaVirtual(string nombre, int horasUso, double tarifaFija) : base(nombre, horasUso)
        {
            this.tarifaFija = tarifaFija;
        }

        public override void CalcularCosto()
        {
            Console.WriteLine("Costo de la instancia virtual: $" + (this.tarifaFija * this.horasUso));
        }
    }
        public class AlmacenamientoS3 : ServicioCloud
        {
            public int gbUsados;
            public double tarifaGb = 1000.00;

            public AlmacenamientoS3(string nombre, int horasUso, int gbUsados) : base(nombre, horasUso)
            {
                this.gbUsados = gbUsados;
            }

            public override void CalcularCosto()
            {
                Console.WriteLine("Costo de la instancia virtual: $" + (this.tarifaGb * this.gbUsados));
            }
        }
}







