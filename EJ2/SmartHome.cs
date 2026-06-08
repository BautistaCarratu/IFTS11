namespace Automatizacion_Hogar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AireAcondicionado aire = new AireAcondicionado("BGH modelo Qatar");
            Lampara lampara = new Lampara("LED china");

            aire.Encender();
            Console.WriteLine();
            lampara.Encender();

        }
    }

    public class Dispositivo 
    {
        String nombre;
        bool estado = false;

        public Dispositivo(String nombre)
        {
            this.nombre = nombre;
        }
        public virtual void Encender()
        {
            estado = true;
            Console.WriteLine("El dispositivo " + this.nombre + " se ha encendido.");
        }
        
    }

    public class Lampara : Dispositivo
    { 
        int intensidad = 0;
        public Lampara(String nombre) : base(nombre)
        {
        }
        public override void Encender()
        { 
            base.Encender();
            intensidad = 50;
            Console.WriteLine("La lámpara se ha encendido con una intensidad de " + intensidad + "%.");
        }
    }
    public class AireAcondicionado : Dispositivo
    {
        int temperatura;
        public AireAcondicionado(string nombre) : base(nombre)
        { 
        }
        public override void Encender()
        {
            base.Encender();
            this.temperatura = 24;
            Console.WriteLine("El aire acondicionado se ha encendido con una temperatura de " + this.temperatura + "°C ");
        }
    }






}
