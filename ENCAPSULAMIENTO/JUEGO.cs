namespace JUEGO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personaje personaje = new Personaje("Pikachu",89);
            Console.WriteLine("ps actuales: "+personaje.getVida());
            Console.WriteLine("Pikachu se toma una poción (150 ps de curación)");
            personaje.setVida(150);
            Console.WriteLine("");
            Console.WriteLine("ps actuales: " + personaje.getVida());
            Console.WriteLine("Pikachu recibe un ataque de -200 ps");
            personaje.setVida(-200);
            Console.WriteLine("");
            Console.WriteLine("ps actuales: " + personaje.getVida());
            Console.WriteLine("RIP");    



        }
    }
    public class Personaje 
    {
        private int vida;
        private string nombre;

        public Personaje() 
        {
        
        }
        public Personaje(string nombre, int vida)
        {
            this.nombre = nombre;
            this.vida = vida;
        }

        public void setVida(int vida)
        {
            if (vida < 0)
            {
                this.vida=0;
            }
            if (vida > 100)
            {
                this.vida= 100;
            }
        }
        public int getVida()
        {
            return this.vida;
        }
    }
}
