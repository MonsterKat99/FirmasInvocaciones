namespace FirmasInvocaciones

{

    using System;

    class Persona
    {
        public string Nombre;
        public int Edad;
    }

    class Program
    {
        static void Main()
        {

            MostrarBienvenida();
            ImprimirSuma(5, 3);

            int secreto = ObtenerNumeroSecreto();
            int resultado = Sumar(4, 6);

            MostrarMensaje("Hola mundo");
            string saludo = ObtenerSaludo("Sebastián");

            double promedio = CalcularPromedio(new int[] {2, 4, 6, 8});
            ImprimirArray(new int[] { 1, 2, 3 });

            int[] ceros = CrearArrayCeros(3);

            ImprimirMatriz(new int[2, 2] { { 1, 2 }, { 3, 4 } });
            int[,] identidad = CrearMatrizIdentidad(3);

            bool esPar = EsPar(8);
            char letra = ObtenerPrimeraLetra("Mariana");
            float area = CalcularAreaTriangulo(4.5f, 3.0f);

            Persona persona1 = new Persona { Nombre = "Ana", Edad = 22 };
            MostrarDatosPersona(persona1);

            Persona nuevaPersona = CrearPersona("Jesus", 20);

            long factorialResultado = Factorial(10);

            MostrarDatosVarios(5, 3.14, "texto", true);

            string[] palabras = DividirFrase("hola mundo scripting");

            bool tieneNumeros = ContieneNumeros("clave123");

            Console.WriteLine("Programa ejecutado. Presione una tecla para salir...");
            Console.ReadKey();


       
            static void MostrarBienvenida() { }

            static void ImprimirSuma(int a, int b) { }

            static int ObtenerNumeroSecreto() { return 0; }

            static int Sumar(int a, int b) { return 0; }

            static void MostrarMensaje(string mensaje) { }

            static string ObtenerSaludo(string nombre) { return null; }

            static double CalcularPromedio(int[] numeros) { return 0.0; }

            static void ImprimirArray(int[] numeros) { }

            static int[] CrearArrayCeros(int tamano) { return null; }

            static void ImprimirMatriz(int[,] matriz) { }

            static int[,] CrearMatrizIdentidad(int n) { return null; }

            static bool EsPar(int numero) { return false; }

            static char ObtenerPrimeraLetra(string palabra) { return ' '; }

            static float CalcularAreaTriangulo(float baseTriangulo, float altura) { return 0f; }

            static void MostrarDatosPersona(Persona p) { }

            static Persona CrearPersona(string nombre, int edad) { return null; }

            static long Factorial(int n) { return 0; }

            static void MostrarDatosVarios(int a, double b, string c, bool d) { }

            static string[] DividirFrase(string frase) { return null; }

            static bool ContieneNumeros(string texto) { return false; }



        }
    }
}
