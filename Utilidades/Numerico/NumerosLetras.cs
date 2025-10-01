using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilidades
{
    internal class NumerosLetras
    {
        // --- CONJUNTOS DE PALABRAS BASE ---

        private static readonly string[] _unidades =
        {
        "", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve", "diez",
        "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete", "dieciocho", "diecinueve"
    };

        private static readonly string[] _decenas =
        {
        "", "", "veinte", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa"
    };

        private static readonly string[] _centenas =
        {
        "", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos", "seiscientos", "setecientos", "ochocientos", "novecientos"
    };

        private static readonly string[] _potencias =
        {
        "", "mil", "millón", "millones", "billón", "billones"
    };

        // -------------------------------------------------------------------------------------------------
        // --- FUNCIONES PÚBLICAS DE ENTRADA ---
        // -------------------------------------------------------------------------------------------------

        /// <summary>
        /// Convierte un valor decimal a su representación textual en español, incluyendo los centavos.
        /// Esta es la función recomendada para manejar valores monetarios.
        /// </summary>
        /// <param name="number">El número decimal a convertir (ej. 10545.15).</param>
        /// <param name="monedaNombre">El nombre de la unidad monetaria (ej. "PESOS").</param>
        /// <param name="centavosDenominacion">La denominación de los centavos (ej. "/100 M.N.").</param>
        /// <returns>La representación textual del número monetario en mayúsculas.</returns>
        public  string ConvertirDecimalALetras(
        decimal number,
        string monedaNombre = "PESOS",
        string centavosDenominacion = "/100 M.N.")
        {
            decimal numeroRedondeado = Math.Round(number, 2, MidpointRounding.AwayFromZero);
            long parteEntera = (long)Math.Truncate(numeroRedondeado);
            int parteDecimal = (int)((numeroRedondeado - parteEntera) * 100);

            // Si la parte entera es 1 (ej. 1.00) se debe decir "UN PESO"
            string nombreMonedaAjustado = (parteEntera == 1 && parteDecimal == 0)
                                         ? monedaNombre.Replace("S", "") // Quita la 'S' si es plural (ej. PESO)
                                         : monedaNombre;

            string textoEntero = ConvertirNumeroALetras(parteEntera);
            string textoDecimal = $" CON {parteDecimal:00}{centavosDenominacion}";

            return $"{textoEntero} {nombreMonedaAjustado}{textoDecimal}".ToUpper().Trim().Replace("  ", " ");
        }


        /// <summary>
        /// Convierte un número entero a su representación textual en español.
        /// </summary>
        /// <param name="number">El número a convertir (soporta hasta 999 billones).</param>
        /// <returns>La representación textual del número.</returns>
        public string ConvertirNumeroALetras(long number)
        {
            if (number == 0)
            {
                return "cero";
            }

            if (number < 0)
            {
                return "menos " + ConvertirNumeroALetras(Math.Abs(number));
            }

            StringBuilder result = new StringBuilder();
            long tempNumber = number;
            // powerIndex ahora rastrea los grupos de miles: 0=Unidades, 1=Miles, 2=Millones, 3=Billones, etc.
            int powerIndex = 0;

            while (tempNumber > 0)
            {
                int hundreds = (int)(tempNumber % 1000);

                if (hundreds > 0)
                {
                    string blockText = ConvertirCientos(hundreds);
                    string powerText = "";

                    if (powerIndex > 0)
                    {
                        if (powerIndex == 1) // MILES
                        {
                            // Se usa "mil" para 1000 y se omite la palabra del bloque.
                            powerText = (hundreds == 1) ? "mil " : " mil ";
                            if (hundreds == 1) blockText = "";
                        }
                        else if (powerIndex == 2) // MILLONES
                        {
                            // Si hundreds es 1, usamos _potencias[2] (millón), si no, _potencias[3] (millones)
                            powerText = (hundreds == 1 ? " " + _potencias[2] + " " : " " + _potencias[3] + " ");
                        }
                        else if (powerIndex == 3) // BILLONES
                        {
                            // Si hundreds es 1, usamos _potencias[4] (billón), si no, _potencias[5] (billones)
                            powerText = (hundreds == 1 ? " " + _potencias[4] + " " : " " + _potencias[5] + " ");
                        }
                    }

                    result.Insert(0, blockText + powerText);
                }

                tempNumber /= 1000;
                // La CORRECCIÓN clave: powerIndex se incrementa de 1 en 1 para rastrear el grupo de 1000.
                powerIndex++;
            }

            return result.ToString().Trim().Replace("  ", " ");
        }
        // -------------------------------------------------------------------------------------------------
        // --- FUNCIÓN PRIVADA AUXILIAR ---
        // -------------------------------------------------------------------------------------------------

        /// <summary>
        /// Convierte un número entre 0 y 999 a su representación textual.
        /// </summary>
        private static string ConvertirCientos(int number)
        {
            StringBuilder result = new StringBuilder();

            // 1. Cientos
            int hundreds = number / 100;
            int remainder = number % 100;

            if (hundreds > 0)
            {
                if (hundreds == 1 && remainder == 0)
                {
                    result.Append("cien");
                }
                else
                {
                    result.Append(_centenas[hundreds]);
                }
            }

            // 2. Decenas y Unidades (0 a 99)
            if (remainder > 0)
            {
                if (result.Length > 0)
                {
                    result.Append(" ");
                }

                if (remainder < 20)
                {
                    result.Append(_unidades[remainder]);
                }
                else
                {
                    int tens = remainder / 10;
                    int units = remainder % 10;

                    if (tens == 2)
                    {
                        // Caso especial: 'veintiuno', 'veintidós', etc.
                        result.Append("veinti");
                        result.Append(_unidades[units]);
                    }
                    else
                    {
                        result.Append(_decenas[tens]);

                        if (units > 0)
                        {
                            // Se unen con 'y' (ej. 'treinta y uno')
                            result.Append(" y ");
                            result.Append(_unidades[units]);
                        }
                    }
                }
            }

            return result.ToString();
        }

    }
}
