namespace Liquidacion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double sueldoBase = 452573.981;
            Administrativo adm = new Administrativo("Panchito", sueldoBase);
            TecnicoInstalador tecnico = new TecnicoInstalador("Juanchi", sueldoBase,15);

            adm.calcularSueldo();
            tecnico.calcularSueldo();
        }
    }
    public class Empleado 
    {
        public string nombre;
        public double sueldo;

        public Empleado(string nombre, double sueldo)
        {
            this.nombre = nombre;
            this.sueldo = sueldo;
        }
        public virtual void calcularSueldo()
        {
            Console.WriteLine("El sueldo del empleado " + this.nombre + " es de: $" + this.sueldo);
        }
    }
    public class Administrativo : Empleado
    {
        public Administrativo(string nombre, double sueldo) : base(nombre, sueldo)
        {
        }
        public override void calcularSueldo()
        {
            base.calcularSueldo();
        }
    }
    public class TecnicoInstalador : Empleado
    {
        public int instalacionesRealizadas;
        public double bonoPorInstalacion = 10000.00;

        public TecnicoInstalador(string nombre, double sueldo, int instalacionesRealizadas) : base(nombre, sueldo)
        {
            this.instalacionesRealizadas = instalacionesRealizadas;
        }
        public override void calcularSueldo()
        {

            Console.WriteLine("El sueldo del técnico instalador " + this.nombre + " es de: $" + (this.sueldo + (this.instalacionesRealizadas * bonoPorInstalacion)));
        }

    }



}
