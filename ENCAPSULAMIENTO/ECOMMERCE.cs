namespace ECOMMERCE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            ProductoImportado producto = new ProductoImportado(1500, 3000);
            Console.WriteLine("Precio de venta: " + producto.getPrecioVenta());
            producto.CalcularPrecioImportacion();

            producto.setPrecioVenta(4500);
            Console.WriteLine("Precio de venta actualizado: "+producto.getPrecioVenta());
        }
    }

    public class Producto 
    {
        protected float costoFabricacion;
        private float precioVenta;

        public Producto() 
        {
        
        }
        public Producto(float costoFabricacion, float precioVenta)
        {
            this.costoFabricacion = costoFabricacion;
            this.precioVenta = precioVenta;
        }

        public void setPrecioVenta(float precioVenta)
        {
            this.precioVenta = precioVenta;
        }
        public float getPrecioVenta()
        {
            return this.precioVenta;
        }
    }

    public class ProductoImportado : Producto
    {
        public ProductoImportado() : base()
        {

        }
        public ProductoImportado(float costoFabricacion, float precioVenta) : base(costoFabricacion, precioVenta)
        {

        }

        public void CalcularPrecioImportacion()
        {
            Console.WriteLine("Precio de importación "+this.costoFabricacion * 1.35f);
        }
        
    }
}
