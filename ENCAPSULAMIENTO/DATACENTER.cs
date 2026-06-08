namespace MONITOREO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DispositivoRed[] datacenter = new DispositivoRed[4];
            datacenter[0] = new Router("10.0.0.1");
            datacenter[1] = new Router("192.168.0.1");
            datacenter[2] = new Switch("192.168.0.2");
            datacenter[3] = new Switch("10.0.0.2");

            foreach (DispositivoRed dispositivo in datacenter) 
            {
                dispositivo.EjecutarDiagnostico();
            }
        }
    }

    public abstract class DispositivoRed 
    {
        public string ip;

        public DispositivoRed()
        {

        }
        public DispositivoRed(string ip)
        {
            this.ip = ip;
        }

        public abstract void EjecutarDiagnostico();
    }

    public class Router : DispositivoRed
    {
        public Router(): base() 
        {
        }
        public Router(string ip) : base(ip)
        {
        }
        public override void EjecutarDiagnostico()
        {
            Console.WriteLine("Revisando tablas de ruteo en " + this.ip);
            
        }
    }
    public class Switch : DispositivoRed
    {
        public Switch() : base()
        {
        }
        public Switch(string ip) : base(ip)
        {
        }
        public override void EjecutarDiagnostico()
        {
            Console.WriteLine("Revisando puertos VLAN en " + this.ip);

        }
    }
}
