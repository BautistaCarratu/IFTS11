using System.Runtime.ConstrainedExecution;

namespace FECHACUMPLE
{
//2) Hacer un programa donde al ingresar la fecha actual(podemos escribirla
//en el método Main, no necesariamente que la tome por consola a través
//del teclado) y compruebe si corresponde al día de tu cumpleaños mediante
//un método.Mostrar un mensaje de felicitaciones en tal caso.
    internal class Program
    {
        static void Main(string[] args)
        {

            int anioActual = DateTime.Now.Year;


            Fecha fechaActual = new Fecha();
            Console.WriteLine("Ingrese el día actual:");
            fechaActual.dia = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el mes actual:");
            fechaActual.mes = int.Parse(Console.ReadLine());
            fechaActual.anio=anioActual;

            Console.WriteLine("FECHA ACTUAL:"+fechaActual.dia+"/"+fechaActual.mes+"/"+anioActual);
            fechaActual.Cumple();

        }


        class Fecha
        {
            public int dia;
            public int mes;
            public int anio;
            public void Cumple(int diaCumple=1, int mesCumple=11, int anioCumple=2006)
            {
                if(this.dia == diaCumple && this.mes == mesCumple)
                {
                    Console.WriteLine("Felices "+(this.anio-anioCumple)+" años!");
                }
                else
                {
                    Console.WriteLine("Hoy no es mi cumpleaños.");
                }

            }
        }
    }

}
