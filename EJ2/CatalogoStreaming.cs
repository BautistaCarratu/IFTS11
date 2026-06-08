namespace Catálogo_de_Streaming
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cancion sayyouwill = new Cancion("Kanye West", "Say You Will", 377);
            sayyouwill.reproducir();

            Console.WriteLine();

            Podcast wildproject = new Podcast("Jordi Wild", "Netanyahu vs Goku WILD PROJECT #1041", 3644);
            wildproject.reproducir();
        }
    }
    public class Contenido 
    { 
    
        string titulo;
        int duracionSeg;

        public Contenido(string titulo, int duracion)
        {
            this.titulo = titulo;
            this.duracionSeg = duracion;
            
        }

        public virtual void reproducir()
        {
            Console.WriteLine("Reproduciendo: " + this.titulo + " con una duracion de: " + (this.duracionSeg/60) + ":" + (this.duracionSeg-(this.duracionSeg/60)*60));
                                                                                                                                        //quedo muy bueno jaja
        }
    }

    public class Cancion : Contenido
    {
        string artista;
        
        public  Cancion(string artista, string titulo, int duracion) : base(titulo, duracion)  
        {
            this.artista = artista;
        }
        public override void reproducir()
        {
            base.reproducir();
            Console.WriteLine("Artista: " + this.artista);
        }
    }

    public class Podcast : Contenido
    { 
         string anfitrion;

        public Podcast(string anfitrion, string titulo, int duracion) : base(titulo, duracion)
        {
            this.anfitrion = anfitrion;
        }   
        public override void reproducir()
        {
            base.reproducir();
            Console.WriteLine("Anfitrion: " + this.anfitrion);
        }
    }
}
