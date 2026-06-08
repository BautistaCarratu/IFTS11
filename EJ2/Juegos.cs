namespace Sistema_de_Inventario
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JuegoFisico carlosduty = new JuegoFisico(2.5f, "CARLOS DUTY STORM 4", 72.99);
            carlosduty.MostrarDetalle();

            Console.WriteLine();

            JuegoDigital dbxv = new JuegoDigital(124.55f, "Dragon Ball Xenoverse 3", 91.218);
            dbxv.MostrarDetalle();
        }
    }
    public class Juego
    {
        public string titulo;
        public double precio;

        public Juego(string titulo, double precio) 
        {
            this.titulo = titulo;
            this.precio = precio;
        }

        public virtual void MostrarDetalle()
        {
            Console.WriteLine("Juego: " + this.titulo);
            Console.WriteLine("Precio: $" + this.precio);
        }
    }

    public class JuegoFisico : Juego
    {
        float peso;
         public JuegoFisico(float peso, string titulo, double precio) : base(titulo, precio)    
        {
            this.peso = peso;

        }
        public override void MostrarDetalle()
        {
            base.MostrarDetalle();
            Console.WriteLine("Tipo: Juego Físico");
            Console.WriteLine("Peso Paquete: " + this.peso + " kg");
        }

    }
    public class JuegoDigital : Juego
    {
        float pesoGB;
        public JuegoDigital(float pesoGB, string titulo, double precio) : base(titulo, precio)
        {
            this.pesoGB = pesoGB;

        }
        public override void MostrarDetalle()
        {
            base.MostrarDetalle();
            Console.WriteLine("Tipo: Juego Digital");
            Console.WriteLine("Peso: " + this.pesoGB + " GB");
        }


    }






}
