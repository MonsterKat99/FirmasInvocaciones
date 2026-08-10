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


            // 1. Sin parámetros, sin retorno
            static void MostrarBienvenida() { }

            // 2. Con parámetros, sin retorno
            static void ImprimirSuma(int a, int b) { }

            // 3. Sin parámetros, con retorno
            static int ObtenerNumeroSecreto() { return 0; }

            // 4. Con parámetros, con retorno (int)
            static int Sumar(int a, int b) { return 0; }

            // 5. Con parámetro string, sin retorno
            static void MostrarMensaje(string mensaje) { }

            // 6. Con parámetro string, con retorno string
            static string ObtenerSaludo(string nombre) { return null; }

            // 7. Con parámetro array, con retorno double
            static double CalcularPromedio(int[] numeros) { return 0.0; }

            // 8. Con parámetro array, sin retorno
            static void ImprimirArray(int[] numeros) { }

            // 9. Con parámetro int, con retorno array
            static int[] CrearArrayCeros(int tamano) { return null; }

            // 10. Con parámetro matriz, sin retorno
            static void ImprimirMatriz(int[,] matriz) { }

            // 11. Con parámetro int, con retorno matriz
            static int[,] CrearMatrizIdentidad(int n) { return null; }

            // 12. Con parámetro int, con retorno bool
            static bool EsPar(int numero) { return false; }

            // 13. Con parámetro string, con retorno char
            static char ObtenerPrimeraLetra(string palabra) { return ' '; }

            // 14. Con parámetros float, con retorno float
            static float CalcularAreaTriangulo(float baseTriangulo, float altura) { return 0f; }

            // 15. Con parámetro tipo clase, sin retorno
            static void MostrarDatosPersona(Persona p) { }

            // 16. Con parámetros, con retorno tipo clase
            static Persona CrearPersona(string nombre, int edad) { return null; }

            // 17. Con parámetro int, con retorno long
            static long Factorial(int n) { return 0; }

            // 18. Con múltiples parámetros de distinto tipo, sin retorno
            static void MostrarDatosVarios(int a, double b, string c, bool d) { }

            // 19. Con parámetro string, con retorno array de strings
            static string[] DividirFrase(string frase) { return null; }

            // 20. Con parámetro string, con retorno bool
            static bool ContieneNumeros(string texto) { return false; }



        }
    }
}
