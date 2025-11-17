using System.Security.Cryptography;

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("***** JUEGO DE ARITMETICA *****");
Console.WriteLine("--------------------------------");
Console.WriteLine();
Random aleatorio = new Random();  //definimos una variable para numeros aleatorios de tipo Random

Console.WriteLine("Seleccione Dificultad: ");
Console.WriteLine("1. Facil (1-10)");
Console.WriteLine("2. Facil (1-50)");
Console.WriteLine("3. Facil (1-100)");
Console.WriteLine("Opcion: ");
int opcion =int.Parse(Console.ReadLine());  

int dificultad = 10;


if (opcion == 2) dificultad = 50;
else
if (opcion == 3) dificultad = 100;

int correctas = 0;
int incorrectas = 0;
bool seguirjugando = true;

while (seguirjugando)
{

    int n1 = aleatorio.Next(1, dificultad + 1);
    int n2 = aleatorio.Next(1, dificultad + 1);
    byte operacion = (byte)aleatorio.Next(1, 5); // casteo a byte  1 suma, 2 resta, 3 multiplicacion y 4 division
    int respuesta = 0;

    Console.ForegroundColor = ConsoleColor.White;

    switch (operacion)
    {
        case 1:   // suma
            Console.WriteLine($"La suma de {n1} + {n2} = ?");
            respuesta = n1 + n2;
            break;

        case 2:
            Console.WriteLine($"La resta de {n1} - {n2} = ?");
            respuesta = n1 - n2;
            break;
        case 3:
            Console.WriteLine($"La multiplicacion de {n1} * {n2} = ?");
            respuesta = n1 * n2;
            break;
        case 4:
            Console.WriteLine($"La division de {n1} / {n2} = ?");
            respuesta = n1 / n2;
            break;
            default:
            break;
            Console.Write("Pulse una Tecla:");
            Console.ReadLine();
    }


    int intentos = 3;
    bool acierto = false;

    while (intentos > 0 && !acierto)
    {
        Console.Write("Digite la respuesta correcta...:  ");
        int resultado;
        bool esNumero = int.TryParse(Console.ReadLine(), out resultado);

        if (!esNumero)
        {
            Console.WriteLine("Debe digitar un numero: ");
        }

        if (respuesta! == resultado)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Respuesta Correcta");
            correctas++;
            acierto = true;
        }
        else
        {
            intentos--;
            if (intentos > 0)
                Console.WriteLine($"Incorrecto.Quedan {intentos} intentos.");
            else
                Console.WriteLine($"Incorrecto. La respuesta es {respuesta}");
            Console.Write("Pulse una Tecla:");
            Console.ReadLine();
        }
    }
}

  