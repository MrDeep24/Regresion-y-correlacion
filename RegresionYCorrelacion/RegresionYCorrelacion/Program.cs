using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Programa3A_RegresionCorrelacion
{
    // Clase para almacenar cada par ordenado (X, Y)
    public class Punto
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Punto(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    // Estructura con los resultados estadísticos de la regresión y correlación
    public class ResultadoRegresion
    {
        public int N { get; set; }
        public double Beta0 { get; set; }
        public double Beta1 { get; set; }
        public double R { get; set; }
        public double R2 { get; set; }
        public double Xk { get; set; }
        public double Yk { get; set; }
    }

    // Módulo de cálculos de Regresión Lineal y Correlación
    public static class CalculadoraRegresion
    {
        public static ResultadoRegresion Calcular(LinkedList<Punto> datos, double xk)
        {
            int n = datos.Count;
            if (n < 2)
                throw new InvalidOperationException("Se requieren al menos 2 pares de datos (X, Y).");

            double sumaX = 0;
            double sumaY = 0;
            double sumaXY = 0;
            double sumaX2 = 0;
            double sumaY2 = 0;

            foreach (Punto p in datos)
            {
                sumaX += p.X;
                sumaY += p.Y;
                sumaXY += p.X * p.Y;
                sumaX2 += p.X * p.X;
                sumaY2 += p.Y * p.Y;
            }

            double mediaX = sumaX / n;
            double mediaY = sumaY / n;

            double denominadorBeta1 = sumaX2 - (n * mediaX * mediaX);
            if (Math.Abs(denominadorBeta1) < 1e-12)
                throw new InvalidOperationException("División por cero al calcular Beta1 (todos los valores de X son iguales).");

            double beta1 = (sumaXY - (n * mediaX * mediaY)) / denominadorBeta1;
            double beta0 = mediaY - (beta1 * mediaX);

            double numR = (n * sumaXY) - (sumaX * sumaY);
            double denR = Math.Sqrt(((n * sumaX2) - (sumaX * sumaX)) * ((n * sumaY2) - (sumaY * sumaY)));
            if (Math.Abs(denR) < 1e-12)
                throw new InvalidOperationException("División por cero al calcular el coeficiente de correlación r.");

            double r = numR / denR;
            double r2 = r * r;
            double yk = beta0 + (beta1 * xk);

            return new ResultadoRegresion
            {
                N = n,
                Beta0 = beta0,
                Beta1 = beta1,
                R = r,
                R2 = r2,
                Xk = xk,
                Yk = yk
            };
        }
    }

    // Programa principal
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== PROGRAMA 3A (PSP1): REGRESIÓN LINEAL Y CORRELACIÓN ===");
            Console.WriteLine("1) Ingresar pares (X, Y) desde teclado");
            Console.WriteLine("2) Leer pares (X, Y) desde archivo (.txt)");
            Console.WriteLine("3) Ejecutar las 4 pruebas de la Tabla 6.1 (xk = 386)");
            Console.Write("Elige una opción: ");

            string opcion = Console.ReadLine();

            try
            {
                switch (opcion)
                {
                    case "1":
                        var listaTeclado = LeerDesdeTeclado();
                        double xk1 = PedirValorXk();
                        MostrarResultados("Entrada por teclado", listaTeclado, xk1);
                        break;

                    case "2":
                        Console.Write("Ingrese la ruta del archivo (.txt): ");
                        string ruta = (Console.ReadLine() ?? "").Trim('"');
                        var listaArchivo = LeerDesdeArchivo(ruta);
                        double xk2 = PedirValorXk();
                        MostrarResultados($"Archivo: {Path.GetFileName(ruta)}", listaArchivo, xk2);
                        break;

                    case "3":
                        EjecutarPruebasTabla61();
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static double PedirValorXk()
        {
            while (true)
            {
                Console.Write("\nIngrese el valor estimado xk para calcular yk: ");
                string entrada = Console.ReadLine();
                if (IntentarParsearReal(entrada, out double xk))
                    return xk;

                Console.WriteLine("Valor inválido. Ingrese un número real válido.");
            }
        }

        static LinkedList<Punto> LeerDesdeTeclado()
        {
            var lista = new LinkedList<Punto>();
            Console.WriteLine("\nIngrese cada par X Y separado por espacio o ';' (ENTER vacío para terminar):");

            while (true)
            {
                Console.Write($"Par #{lista.Count + 1} (X Y): ");
                string entrada = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entrada))
                    break;

                if (IntentarParsearPar(entrada, out Punto punto))
                    lista.AddLast(punto);
                else
                    Console.WriteLine("Formato inválido. Ejemplo válido: 130 160 o 130;160");
            }
            return lista;
        }

        static LinkedList<Punto> LeerDesdeArchivo(string ruta)
        {
            var lista = new LinkedList<Punto>();
            if (!File.Exists(ruta))
                throw new FileNotFoundException("El archivo especificado no existe.", ruta);

            foreach (string linea in File.ReadLines(ruta))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                if (IntentarParsearPar(linea.Trim(), out Punto punto))
                    lista.AddLast(punto);
                else
                    Console.WriteLine($"Advertencia: Se omitió la línea inválida '{linea}'.");
            }
            return lista;
        }

        static bool IntentarParsearPar(string linea, out Punto punto)
        {
            punto = null;
            string[] partes;

            if (linea.Contains(";"))
                partes = linea.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            else if (linea.Contains("\t") || linea.Contains(" "))
                partes = linea.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            else
                partes = linea.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length != 2)
                return false;

            if (IntentarParsearReal(partes[0], out double x) && IntentarParsearReal(partes[1], out double y))
            {
                punto = new Punto(x, y);
                return true;
            }
            return false;
        }

        static bool IntentarParsearReal(string texto, out double resultado)
        {
            resultado = 0;
            if (string.IsNullOrWhiteSpace(texto)) return false;
            string normalizado = texto.Trim().Replace(',', '.');
            return double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out resultado);
        }

        static void MostrarResultados(string titulo, LinkedList<Punto> datos, double xk)
        {
            var res = CalculadoraRegresion.Calcular(datos, xk);

            Console.WriteLine($"\n--- Resultados: {titulo} ---");
            Console.WriteLine($"Pares de datos (n):          {res.N}");
            Console.WriteLine($"Parámetro Beta 0 (β₀):       {res.Beta0:F4}");
            Console.WriteLine($"Parámetro Beta 1 (β₁):       {res.Beta1:F4}");
            Console.WriteLine($"Correlación (r):             {res.R:F4}");
            Console.WriteLine($"Determinación (r²):          {res.R2:F4}");
            Console.WriteLine($"Estimación yk (para xk={res.Xk}): {res.Yk:F2}");
        }

        static void EjecutarPruebasTabla61()
        {
            double[] col1 = { 130, 650, 99, 150, 128, 302, 95, 945, 368, 961 };       // Proxy Estimado
            double[] col2 = { 163, 765, 141, 166, 137, 355, 136, 1206, 433, 1130 };   // Tamaño Plan A&M
            double[] col3 = { 160, 591, 114, 229, 230, 270, 128, 1657, 624, 1503 };   // Tamaño Real A&M
            double[] col4 = { 15.0, 69.9, 6.5, 22.4, 28.4, 65.9, 19.4, 198.7, 38.8, 138.2 }; // Horas Reales
            double xk = 386;

            MostrarResultados("Prueba 1: Proxy Estimado (Col 1) vs Tamaño Real (Col 3)", CrearLista(col1, col3), xk);
            MostrarResultados("Prueba 2: Proxy Estimado (Col 1) vs Horas Reales (Col 4)", CrearLista(col1, col4), xk);
            MostrarResultados("Prueba 3: Plan A&M (Col 2) vs Tamaño Real (Col 3)", CrearLista(col2, col3), xk);
            MostrarResultados("Prueba 4: Plan A&M (Col 2) vs Horas Reales (Col 4)", CrearLista(col2, col4), xk);
        }

        static LinkedList<Punto> CrearLista(double[] xs, double[] ys)
        {
            var lista = new LinkedList<Punto>();
            for (int i = 0; i < xs.Length; i++)
            {
                lista.AddLast(new Punto(xs[i], ys[i]));
            }
            return lista;
        }
    }
}