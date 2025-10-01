using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Utilidades.Numerico
{
    internal class Validaciones
    {
        /*Validar un Código Postal de 5 dígitos*/
        public bool EsCodigoPostalValido(string input)
        {
            // ^\d{5}$ significa:
            // ^    -> Inicia con
            // \d{5} -> Cinco dígitos exactamente (0-9)
            // $    -> Termina aquí
            string patron = @"^\d{5}$";

            if (string.IsNullOrEmpty(input))
                return false;

            return Regex.IsMatch(input, patron);
        }

        /*Sumar o Promediar una Secuencia de Números
         Si la cadena representa una serie de números separados por un delimitador (ej. coma, punto y coma, barra), puedes usar LINQ (Language Integrated Query) para 
        procesar y calcular rápidamente la información. Este enfoque es muy limpio y funcional.
         
         */
        public double CalcularPromedio(string cadenaDeNumeros)
        {
            if (string.IsNullOrWhiteSpace(cadenaDeNumeros))
            {
                return 0.0;
            }

            // 1. Dividir el string en un array de strings (usando ',' como delimitador)
            string[] numerosComoTexto = cadenaDeNumeros.Split(',');

            // 2. Usar LINQ para intentar parsear y calcular el promedio:
            try
            {
                double promedio = numerosComoTexto
                    .Select(s => double.TryParse(s.Trim(), out double numero) ? numero : (double?)null) // Intenta parsear cada elemento
                    .Where(n => n.HasValue) // Filtra cualquier elemento que no se pudo parsear (es null)
                    .Average(n => n.Value); // Calcula el promedio de los valores válidos

                return promedio;
            }
            catch (InvalidOperationException)
            {
                // Se lanza si la colección final (después del Where) está vacía.
                Console.WriteLine("Advertencia: No se encontraron números válidos para promediar.");
                return 0.0;
            }
        }

        /*Formatear y Estandarizar la Salida (Culturas y Formatos)
         Cuando tomas una cadena numérica, a menudo necesitas garantizar que se muestre al usuario final con el formato correcto de su región (CultureInfo). 
        Esto es vital para las aplicaciones globales. Puedes tomar un long o decimal y formatearlo de varias maneras usando el método ToString():
         */
        public  string FormatearMoneda(decimal cantidad, string codigoCultura)
        {
            // Crear el objeto CultureInfo para la región deseada
            CultureInfo cultura = new CultureInfo(codigoCultura);

            // El formato "C" significa "Currency" (Moneda) y aplica las reglas de la cultura
            return cantidad.ToString("C", cultura);
        }

        /*
         Caso de Uso: Convertir un String Hexadecimal a un Entero

        La clase Convert de .NET tiene un método muy útil llamado ToInt32(string, base) o ToInt64(string, base) que hace esta conversión por ti.
         */


        public string ConvertirBases(string valorHex, string valorBin)
        {
            // Convertir Hexadecimal a Entero (Base 16)
            int valorDecimal = Convert.ToInt32(valorHex, 16);
            Console.WriteLine($"Hex '{valorHex}' -> Decimal: {valorDecimal}");
            // Salida: Hex 'FF' -> Decimal: 255

            // Convertir Binario a Entero (Base 2)
            long valorDecimalL = Convert.ToInt64(valorBin, 2);
            Console.WriteLine($"Bin '{valorBin}' -> Decimal: {valorDecimalL}");
            // Salida: Bin '101010' -> Decimal: 42

            // Y viceversa (Decimal a Hexadecimal/Binario):
            string hexOutput = valorDecimal.ToString("X"); // X para Hexadecimal
            string binOutput = Convert.ToString(valorDecimal, 2); // Base 2 para Binario

            return $"Decimal: {valorDecimal} -> Hex: {hexOutput},  Bin '{valorBin}'-> Decimal: {valorDecimalL}";
        }

    }
}
