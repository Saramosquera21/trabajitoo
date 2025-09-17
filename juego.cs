using System;

class Program
{
    static void Main()
    {
        // 1. Solicitar al usuario el número máximo
        Console.WriteLine("JUEGO: ADIVINA EL NÚMERO");
        Console.WriteLine("------------------------");
        Console.Write("Ingresa el número máximo: ");
        
        string respuesta = Console.ReadLine();
        int numeroMaximo = Convert.ToInt32(respuesta);
        
        // 2. Verificar si el número máximo es mayor que cero
        if (numeroMaximo <= 0)
        {
            Console.WriteLine("ERROR: El número debe ser mayor que cero");
            Console.WriteLine("No se puede jugar");
        }
        else
        {
            // 3. Calcular un número aleatorio entre 0 y el número máximo
            Random generador = new Random();
            int numeroSecreto = generador.Next(0, numeroMaximo + 1);
            
            // 4. Pedir al usuario que adivine el número
            Console.WriteLine("¡He elegido un número secreto!");
            Console.Write("Adivina el número entre 0 y " + numeroMaximo + ": ");
            
            string intento = Console.ReadLine();
            int numeroUsuario = Convert.ToInt32(intento);
            
            // 5. Mostrar si el usuario ganó o perdió
            if (numeroUsuario == numeroSecreto)
            {
                Console.WriteLine("¡GANASTE! 🎉");
                Console.WriteLine("Adivinaste el número correcto: " + numeroSecreto);
            }
            else
            {
                Console.WriteLine("¡PERDISTE! 😢");
                Console.WriteLine("El número correcto era: " + numeroSecreto);
                Console.WriteLine("Tu intento fue: " + numeroUsuario);
            }
            
            Console.WriteLine("Juego terminado. ¡Gracias por jugar!");
        }
    }
}