namespace Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String autorABuscar;

            Libro[] libros = new Libro[4];
            libros[0] = new Libro("Libro 1","Fulano",1996);
            libros[1] = new Libro("Libro A", "Mengano", 1980);
            libros[2] = new Libro("Libro 2", "Fulano", 1999);
            libros[3] = new Libro("Biblia", "Dios", 0);

            autorABuscar = "Fulano";
            foreach (Libro libro in libros)
            {
                if(libro.autor == autorABuscar)
                {
                    Console.WriteLine("Título: "+libro.titulo);
                }
            }





        }
    }

    public class Libro
    {
        public string titulo;
        public string autor;
        public int anioPublicacion;

        public Libro() 
        {
        
        }
        public Libro(string titulo, string autor, int anioPublicacion)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.anioPublicacion = anioPublicacion;
        }

    }
}
