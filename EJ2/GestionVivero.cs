namespace Gestion_de_Vivero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlantaCarnivora plantaCarnivora = new PlantaCarnivora("Plantita peligrosa", 1000.00);
            Bonsai bonsai = new Bonsai("Plantita china", 500.00);

            plantaCarnivora.ObtenerCuidados();
            Console.WriteLine();
            bonsai.ObtenerCuidados();

        }
    }
    public class planta
    {
        string nombreCientifico;
        double precio;

        public planta(string nombreCientifico, double precio)
        {
            this.nombreCientifico = nombreCientifico;
            this.precio = precio;
        }
        public virtual void ObtenerCuidados()
        {
            Console.WriteLine("La planta necesita seguir las siguientes instrucciones para su debido cuidado: ");
        }
    }

    public class PlantaCarnivora : planta
    {
        public PlantaCarnivora(string nombreCientifico, double precio) : base(nombreCientifico, precio)
        {

        }
        public override void ObtenerCuidados()
        {
            base.ObtenerCuidados();
            Console.WriteLine("1. La planta debe ser regada con agua destilada o lluvia, evitando el agua del grifo que puede contener minerales dañinos.");
            Console.WriteLine("2. Es importante mantener la planta en un ambiente húmedo, por lo que se recomienda colocarla en un terrario o rociarla regularmente con agua.");
            Console.WriteLine("3. La planta debe recibir luz indirecta, evitando la exposición directa al sol que puede quemar sus hojas.");
            Console.WriteLine("4. Se recomienda alimentar a la planta con insectos vivos o muertos, como moscas o grillos, para proporcionarle los nutrientes necesarios.");
            
        }

    }
    public class Bonsai : planta
    {
        public Bonsai(string nombreCientifico, double precio) : base(nombreCientifico, precio)
        {

        }
        public override void ObtenerCuidados()
        {
            base.ObtenerCuidados();
            Console.WriteLine("1. El bonsái debe ser regado regularmente, asegurándose de que el suelo esté húmedo pero no empapado.");
            Console.WriteLine("2. Es importante mantener el bonsái en un lugar con buena iluminación, evitando la luz directa del sol que puede quemar sus hojas.");
            Console.WriteLine("3. Se recomienda podar el bonsái regularmente para mantener su forma y promover un crecimiento saludable.");
            Console.WriteLine("4. El bonsái debe ser fertilizado cada pocas semanas durante la temporada de crecimiento para asegurar que reciba los nutrientes necesarios.");
        }

    }



}

