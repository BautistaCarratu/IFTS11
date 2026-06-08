using System.Runtime.CompilerServices;

namespace Adm_Socios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SocioVIP vip = new SocioVIP("Pablito", "47571530");
            Socio socio = new Socio("Juancito", "47571531");
            socio.CalcularCuota();
            vip.CalcularCuota();
        }
    }

    public class Socio
    {
        public String nombre;
        public String Dni;
        public double cuota=30500.00;

        public Socio(string nombre, string Dni)
        {
            this.nombre = nombre;
            this.Dni = Dni;
            
        }

        public virtual void CalcularCuota()
        {
            
            Console.WriteLine("La cuota del socio es de: $ " + cuota);
        }
    }

    public class SocioVIP : Socio
    { 
        public double adicionales = 10999.99;

        public SocioVIP(string nombre, string Dni) : base(nombre, Dni)
        {
        }

        public override void CalcularCuota()
        {
            Console.WriteLine("La cuota del socio es de: $ " + (this.cuota+this.adicionales) );
        }
    }
    
        
    












}