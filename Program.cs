using System;

// Definición de la Clase Estudiante
public class Estudiante
{
    // Atributos o Campos de la Clase
    public int ID { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Direccion { get; set; }

    // El requisito clave: Un array para almacenar los 3 números de teléfono
    public string[] NumerosTelefono { get; set; }

    // Constructor de la clase
    public Estudiante(int id, string nombres, string apellidos, string direccion)
    {
        this.ID = id;
        this.Nombres = nombres;
        this.Apellidos = apellidos;
        this.Direccion = direccion;
        // Inicializamos el array de 3 elementos
        this.NumerosTelefono = new string[3]; 
    }

    // Método para mostrar la información completa del estudiante
    public void MostrarInformacion()
    {
        Console.WriteLine("\n=======================================");
        Console.WriteLine("        REGISTRO DE ESTUDIANTE         ");
        Console.WriteLine("=======================================");
        Console.WriteLine($"ID: {ID}");
        Console.WriteLine($"Nombres: {Nombres}");
        Console.WriteLine($"Apellidos: {Apellidos}");
        Console.WriteLine($"Dirección: {Direccion}");
        
        // Iteramos sobre el array para mostrar cada número de teléfono
        Console.WriteLine("\n--- Números de Teléfono (Array) ---");
        for (int i = 0; i < NumerosTelefono.Length; i++)
        {
            Console.WriteLine($"  Teléfono {i + 1}: {NumerosTelefono[i]}");
        }
        Console.WriteLine("-----------------------------------");
    }
}

// 2. Programa Principal (Clase Program)
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("INICIO DEL PROGRAMA DE GESTIÓN DE REGISTROS");

        // Creación de un objeto de la Clase Estudiante
        Estudiante estudianteNuevo = new Estudiante(
            id: 2024001, 
            nombres: "María Fernanda", 
            apellidos: "Gómez Salas", 
            direccion: "Av. Los Sauces N34, Guayaquil"
        );

        // Asignación de los 3 números de teléfono al Array
        estudianteNuevo.NumerosTelefono[0] = "098-765-4321"; // Índice 0
        estudianteNuevo.NumerosTelefono[1] = "04-234-5678";  // Índice 1
        estudianteNuevo.NumerosTelefono[2] = "099-111-2222"; // Índice 2 (el tercer número)

        // Llamada al método para visualizar el registro
        estudianteNuevo.MostrarInformacion();

        Console.WriteLine("\nFIN DEL PROGRAMA. Datos procesados correctamente.");
    }
}