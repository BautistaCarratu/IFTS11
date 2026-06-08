namespace POLIMORFISMO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Planta[] plantas = new Planta[4];
            plantas[0] = new Arbol("Bonsai");
            plantas[1] = new Flor("Tulipán");
            plantas[2] = new Arbol("Eucaliptus");
            plantas[3] = new Flor("Girasol");

            foreach (Planta planta in plantas)
            {
                Console.WriteLine(planta.nombre+" es un/una "+planta);
            }
        }
    }

    public class Planta 
    {
        public string nombre;

        public Planta() 
        {
        
        }
        public Planta(string nombre)
        {
            this.nombre = nombre;
        }
    }

    public class  Arbol : Planta 
    {
        public Arbol() : base() 
        {

        }

        public Arbol(string nombre) : base(nombre)
        {

        }
    }

    public class Flor : Planta
    {
        public Flor() : base()
        {

        }

        public Flor(string nombre) : base(nombre)
        {

        }
    }
}
