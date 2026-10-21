using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto11111
{
    internal class Program
    {
        const string ARCHIVO = "expedientes_essalud.txt";

        // Función: devuelve true si el DNI tiene 8 caracteres y todos son números
        static bool DniValido(string dni)
        {
            if (dni.Length != 8)
            {
                return false;
            }
            foreach (char c in dni)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        // Función: el código debe ser ESS- seguido de 3 dígitos (ej. ESS-001)
        static bool CodigoValido(string codigo)
        {
            if (codigo.Length != 7 || !codigo.StartsWith("ESS-"))
            {
                return false;
            }
            for (int i = 4; i < 7; i++)
            {
                if (!char.IsDigit(codigo[i]))
                {
                    return false;
                }
            }
            return true;
        }

        // Función: el texto no puede estar vacío ni tener ';' (se usa para separar en el archivo)
        static bool TextoValido(string texto)
        {
            return texto.Length > 0 && !texto.Contains(";");
        }

        static void Main(string[] args)
        {
            // La clave del diccionario es el código del expediente
            Dictionary<string, Expediente> expedientes = CargarArchivo();

            string opcion = "";

            while (opcion != "4")
            {
                Console.WriteLine();
                Console.WriteLine("=== MESA DE PARTES ESSALUD ===");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Buscar por codigo");
                Console.WriteLine("3. Listar ordenado");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opcion: ");
                opcion = Console.ReadLine().Trim();

                if (opcion == "1")
                {
                    Registrar(expedientes);
                }
                else if (opcion == "2")
                {
                    Buscar(expedientes);
                }
                else if (opcion == "3")
                {
                    Listar(expedientes);
                }
                else if (opcion == "4")
                {
                    Console.WriteLine("Saliendo...");
                }
                else
                {
                    Console.WriteLine("Opcion no valida.");
                }
            }

            Console.ReadKey();
        }

        static void Registrar(Dictionary<string, Expediente> expedientes)
        {
            if (expedientes.Count >= 100)
            {
                Console.WriteLine("Error: se alcanzo el maximo de 100 expedientes.");
                return;
            }

            Expediente e = new Expediente();

            Console.WriteLine("Codigo (ej. ESS-001):");
            e.Codigo = Console.ReadLine().Trim().ToUpper();
            if (!CodigoValido(e.Codigo))
            {
                Console.WriteLine("Codigo invalido, debe ser ESS- seguido de 3 digitos.");
                return;
            }
            if (expedientes.ContainsKey(e.Codigo))
            {
                Console.WriteLine("Error: el codigo " + e.Codigo + " ya existe.");
                return;
            }

            Console.WriteLine("Nombre del asegurado:");
            e.Nombre = Console.ReadLine().Trim();
            if (!TextoValido(e.Nombre))
            {
                Console.WriteLine("Nombre invalido: no puede estar vacio ni tener ';'.");
                return;
            }

            Console.WriteLine("DNI (8 digitos):");
            e.Dni = Console.ReadLine().Trim();
            if (!DniValido(e.Dni))
            {
                if (e.Dni.Length != 8)
                {
                    Console.WriteLine("DNI invalido, debe tener exactamente 8 caracteres.");
                }
                else
                {
                    Console.WriteLine("DNI invalido, solo puede contener numeros.");
                }
                return;
            }

            Console.WriteLine("Tipo (Subsidio, Reclamo, Historia):");
            e.Tipo = Console.ReadLine().Trim();
            if (!TextoValido(e.Tipo))
            {
                Console.WriteLine("Tipo invalido: no puede estar vacio ni tener ';'.");
                return;
            }

            expedientes.Add(e.Codigo, e);
            GuardarArchivo(expedientes);
            Console.WriteLine("Expediente guardado.");
        }

        static void Buscar(Dictionary<string, Expediente> expedientes)
        {
            Console.WriteLine("Codigo a buscar:");
            string buscado = Console.ReadLine().Trim().ToUpper();

            bool encontrado = expedientes.ContainsKey(buscado);
            if (encontrado)
            {
                Expediente e = expedientes[buscado];
                Console.WriteLine($"{e.Codigo} | {e.Nombre} | {e.Dni} | {e.Tipo}");
            }
            else
            {
                Console.WriteLine("No se encontro.");
            }
        }

        static void Listar(Dictionary<string, Expediente> expedientes)
        {
            if (expedientes.Count == 0)
            {
                Console.WriteLine("No hay expedientes registrados.");
                return;
            }

            List<Expediente> lista = expedientes.Values.ToList();
            var listaOrdenada = lista.OrderBy(e => e.Codigo, StringComparer.Ordinal);

            Console.WriteLine($"{"Codigo",-10}{"Nombre",-30}{"DNI",-12}{"Tipo",-20}");
            foreach (var e in listaOrdenada)
            {
                Console.WriteLine($"{e.Codigo,-10}{e.Nombre,-30}{e.Dni,-12}{e.Tipo,-20}");
            }
        }

        // Lee el archivo de texto y llena el diccionario (si el archivo existe)
        static Dictionary<string, Expediente> CargarArchivo()
        {
            Dictionary<string, Expediente> expedientes = new Dictionary<string, Expediente>();

            if (File.Exists(ARCHIVO))
            {
                string[] lineas = File.ReadAllLines(ARCHIVO);
                foreach (string linea in lineas)
                {
                    string[] campos = linea.Split(';');
                    if (campos.Length == 4 && !expedientes.ContainsKey(campos[0]))
                    {
                        expedientes.Add(campos[0], new Expediente(campos[0], campos[1], campos[2], campos[3]));
                    }
                }
                Console.WriteLine("Se cargaron " + expedientes.Count + " expedientes desde " + ARCHIVO);
            }

            return expedientes;
        }

        // Guarda todos los expedientes en el archivo, una linea por expediente
        static void GuardarArchivo(Dictionary<string, Expediente> expedientes)
        {
            List<string> lineas = new List<string>();
            foreach (Expediente e in expedientes.Values)
            {
                lineas.Add(e.Codigo + ";" + e.Nombre + ";" + e.Dni + ";" + e.Tipo);
            }
            File.WriteAllLines(ARCHIVO, lineas);
        }
    }
}
