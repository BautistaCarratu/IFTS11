namespace CAJERO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CuentaBancaria cuenta = new CuentaBancaria(1000);
            cuenta.depositar(500);
            cuenta.mostrarSaldo();
            cuenta.retirar(500);
            cuenta.mostrarSaldo();
        }
    }
    public class CuentaBancaria 
    {
        private decimal saldo;

        public CuentaBancaria()
        {

        }
        public CuentaBancaria(decimal saldoInicial)
        {
            saldo = saldoInicial;
        }
        public void depositar(decimal cantidad)
        {
            if (cantidad > 0)
            {
                this.saldo = this.saldo + cantidad;
                Console.WriteLine("Deposito exitoso");
                
            }
            else
            {
                Console.WriteLine("Monto inválido");
            }
        }
        public void retirar(decimal cantidad)
        {
            if (cantidad > 0 && cantidad <= saldo)
            {
                this.saldo = this.saldo - cantidad;
                Console.WriteLine("Retiro exitoso");
                
            }
            else
            {
                Console.WriteLine("Monto inválido o saldo insuficiente");
            }
        }
        public void mostrarSaldo()
        {
            Console.WriteLine("Saldo actual: " + this.saldo);
            Console.WriteLine("");
        }
    }


}
