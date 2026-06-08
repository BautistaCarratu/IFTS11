namespace ZOO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal[] animales = new Animal[3];
            animales[0] = new Perro("Fatiga");
            animales[1] = new Gato("Silvestre");
            animales[2] = new Vaca("Salas");
            //v2
            foreach (Animal x in animales)
            {
                x.HacerRuido();
            }
        }
    }
    public abstract class Animal 
    {
        protected string nombre;

        public Animal() 
        {
        
        }
        public Animal(string nombre)
        {
            this.nombre = nombre;
        }

        public abstract void HacerRuido();

    }

    public class Perro : Animal
    {
        public Perro(string nombre) : base(nombre)
        {
        }
        public override void HacerRuido()
        {
            Console.WriteLine("Woofwoof");
        }
    }
    public class Gato : Animal
    {
        public Gato(string nombre) : base(nombre)
        {
        }
        public override void HacerRuido()
        {
            Console.WriteLine("Miaumiau");
        }
    }

    public class Vaca : Animal
    {
        public Vaca(string nombre) : base(nombre)
        {
        }
        public override void HacerRuido()
        {
            Console.WriteLine("muuuuuuuuuu");
        }
    }
}
