namespace USUARIOS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Usuario usuario = new Usuario();
            usuario.setPassword("123");
            usuario.setPassword("12345678");
        }
    }
    public class Usuario
    {
        private string password;

        public Usuario()
        {
            
        }
        public Usuario(string password)
        {
            this.password = password;
        }

        public void setPassword(string password)
        {
            if (password.Length >= 8)
            {
                Console.WriteLine("Contraseña válida.");
                this.password = password;
            }
            else
            {
                Console.WriteLine("La contraseña debe tener al menos 8 caracteres.");
            }
        }
            
        
    }
}
