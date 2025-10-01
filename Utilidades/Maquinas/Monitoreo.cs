using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Utilidades.Maquinas
{
    internal class Monitoreo
    {
        ///<summary>   
        ///1. Monitorización de Recursos del Sistema 
        ///2. Desarrollo de Herramientas de Diagnóstico y Perfilado 
        ///3. Acceso a APIs Nativas de Windows (P/Invoke General) 
        ///</summary>   
        ///

       
            // --- 1. Definición de la Estructura de Datos Nativa ---

            /// <summary>
            /// Estructura que corresponde directamente a la estructura PERFORMANCE_INFORMATION de Windows.
            /// [StructLayout(LayoutKind.Sequential)] es CRUCIAL para que los campos se mapeen 
            /// correctamente a la memoria nativa.
            /// </summary>
            [StructLayout(LayoutKind.Sequential)]
            private struct PERFORMANCE_INFORMATION
            {
                public int cb; // Tamaño de la estructura en bytes
                public uint CommitTotal; // Total de páginas de memoria virtual que se pueden asignar
                public uint CommitLimit; // Límite de memoria virtual
                public uint CommitPeak; // Máximo de memoria virtual asignada
                public uint PhysicalTotal; // Total de páginas de memoria física (RAM)
                public uint PhysicalAvailable; // Páginas de memoria física disponible
                public uint Other1; // Información de caché (sin usar aquí)
                public uint Other2; // Información de caché (sin usar aquí)
                public uint PageSize; // Tamaño de una página de memoria
            }

            // --- 2. Declaración P/Invoke ---

            /// <summary>
            /// Importa la función GetPerformanceInfo desde psapi.dll.
            /// SetLastError = true es una buena práctica para depuración.
            /// </summary>
            [DllImport("psapi.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
             private static extern bool GetPerformanceInfo([Out] out PERFORMANCE_INFORMATION PerformanceInformation,[In] int Size);

        public void ObtenerInfoRendimiento()
        {
            PERFORMANCE_INFORMATION perfInfo;
            int size = Marshal.SizeOf(typeof(PERFORMANCE_INFORMATION));
            // Llamada a la función nativa
            if (GetPerformanceInfo(out perfInfo, size))
            {
                // Cálculo de memoria en MB
                ulong totalPhysicalMB = (perfInfo.PhysicalTotal * perfInfo.PageSize) / (1024 * 1024);
                ulong availablePhysicalMB = (perfInfo.PhysicalAvailable * perfInfo.PageSize) / (1024 * 1024);
                ulong usedPhysicalMB = totalPhysicalMB - availablePhysicalMB;
                Console.WriteLine($"Memoria Física Total: {totalPhysicalMB} MB");
                Console.WriteLine($"Memoria Física Disponible: {availablePhysicalMB} MB");
                Console.WriteLine($"Memoria Física Usada: {usedPhysicalMB} MB");
                Console.WriteLine($"Memoria Física Usada: {usedPhysicalMB} MB");

            }
            else
            {
                // Manejo de errores
                int errorCode = Marshal.GetLastWin32Error();
                Console.WriteLine($"Error al obtener información de rendimiento. Código de error: {errorCode}");
            }
        }
        private const double BytesToMegabytes = 1024.0 * 1024.0;
        public void Main()
        {
            // 1. Crear una instancia de la estructura
            PERFORMANCE_INFORMATION info = new PERFORMANCE_INFORMATION();

            // 2. Establecer el tamaño de la estructura para que la función nativa sepa qué esperar
            info.cb = Marshal.SizeOf(info);

            Console.WriteLine("--- Monitorización de Recursos (Vía P/Invoke) ---");

            // 3. Llamar a la función nativa
            bool success = GetPerformanceInfo(out info, info.cb);

            if (success)
            {
                // 4. Calcular los valores a partir de las páginas

                // Total de RAM instalada
                double totalRamMB = (double)info.PhysicalTotal * info.PageSize / BytesToMegabytes;

                // RAM disponible actualmente
                double availableRamMB = (double)info.PhysicalAvailable * info.PageSize / BytesToMegabytes;

                // Límite de Memoria Virtual (RAM + Paging File)
                double commitLimitMB = (double)info.CommitLimit * info.PageSize / BytesToMegabytes;

                // --- Presentación de Resultados ---
                Console.WriteLine($"Tamaño de Página de Memoria: {info.PageSize / 1024} KB");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"RAM Total del Sistema:        {totalRamMB:N2} MB");
                Console.WriteLine($"RAM Disponible:               {availableRamMB:N2} MB");
                Console.WriteLine($"Límite de Memoria Virtual:    {commitLimitMB:N2} MB");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Porcentaje de RAM Disponible: {((availableRamMB / totalRamMB) * 100):N2}%");
            }
            else
            {
                // Manejo de error si la llamada falla (ej. si no es Windows)
                Console.WriteLine($"Error al llamar a GetPerformanceInfo. Código de error: {Marshal.GetLastWin32Error()}");
            }
        }
        /**************************************************************************************/

        [DllImport("psapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetPerformanceInfo([Out] out InformacionRendimiento PerformanceInformation, [In] int Size);
        [StructLayout(LayoutKind.Sequential)]

        public struct InformacionRendimiento
        {
            public int Size;
            public IntPtr CommitTotal;
            public IntPtr CommitLimit;
            public IntPtr CommitPeak;
            public IntPtr PhysicalTotal;
            public IntPtr PhysicalAvailable;
            public IntPtr SystemCache;
            public IntPtr KernelTotal;
            public IntPtr KernelPaged;
            public IntPtr KernelNonPaged;
            public IntPtr PageSize;
            public int HandlesCount;
            public int ProcessCount;
            public int ThreadCount;
        }
        public static Int64 GetRamDisponible()
        {
            InformacionRendimiento pi = new InformacionRendimiento();
            if (GetPerformanceInfo(out pi, Marshal.SizeOf(pi)))
            {
                return Convert.ToInt64((pi.PhysicalAvailable.ToInt64() * pi.PageSize.ToInt64() / 1048576));
            }
            else
            {
                return -1;
            }

        }
        public static Int64 GetRamTotal()
        {
            InformacionRendimiento pi = new InformacionRendimiento();
            if (GetPerformanceInfo(out pi, Marshal.SizeOf(pi)))
            {
                return Convert.ToInt64((pi.PhysicalTotal.ToInt64() * pi.PageSize.ToInt64() / 1048576));
            }
            else
            {
                return -1;
            }

        }

        
        public void cargarE()
        {
            Int64 disponible = GetRamDisponible();
            Int64 total = GetRamTotal();
            Int64 utilizada = total - disponible;

            Console.WriteLine("Memoria disponible: " + disponible.ToString());
            Console.WriteLine("Memoria utilizada: " + utilizada.ToString());
            Console.WriteLine("Total memoria RAM: " + total.ToString());
        }

    }
}
