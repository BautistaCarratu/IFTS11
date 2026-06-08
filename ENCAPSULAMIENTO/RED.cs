namespace RED
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Server PAMI = new Server("192.168.0.1");
            Console.WriteLine("Estado conexion: "+PAMI.getConectado());
            PAMI.HacerPing();
            Console.WriteLine("Estado conexion: " + PAMI.getConectado());
        }
    }

    public class Server
    {
        protected string ip;
        private bool conectado=false;

        public Server() 
        {
        
        }
        public Server(string ip)
        {
            this.ip = ip;
        }

        public bool getConectado()
        {
            return this.conectado;
        }

        public void HacerPing()
        {
            this.conectado = true;
        }
    }
}
