using System;

namespace ManejoDeErrores
{
    // Clase de error personalizado
    public class EdadInvalidaException : Exception
    {
        public EdadInvalidaException(string mensaje) : base(mensaje) { }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                Console.Write("Ingrese su edad: ");
                int edad = Convert.ToInt32(Console.ReadLine());

                if (edad < 0 || edad > 120)
                {
                    throw new EdadInvalidaException("La edad ingresada no es válida.");
                }

                Console.WriteLine($"Edad registrada correctamente: {edad}");
            }
            catch (EdadInvalidaException ex)
            {
                Console.WriteLine($"Error personalizado: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error: Debe ingresar un número. {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Bloque finally ejecutado. Programa finalizado.");
            }
        }
    }
}
