using System;

// Definición de la clase para la figura geométrica Círculo
public class Circulo
{
    // Encapsulación del dato primitivo para el radio
    // El tipo 'double' se usa para manejar valores decimales para el radio.
    private double _radio;

    // Constructor de la clase Círculo
    // Inicializa el objeto Circulo con un radio dado.
    public Circulo(double radio)
    {
        _radio = radio;
    }

    // Propiedad (Getter) para acceder al radio.
    // Permite leer el valor del radio desde fuera de la clase.
    public double Radio
    {
        get { return _radio; }
    }

    // CalcularArea es una función que devuelve un valor double.
    // Se utiliza para calcular el área de un círculo.
    // Fórmula: Área = $\pi * radio^2$
    public double CalcularArea()
    {
        // Math.PI es una constante de la clase Math que representa el valor de $\pi$.
        return Math.PI * _radio * _radio;
    }

    // CalcularPerimetro es una función que devuelve un valor double.
    // Se utiliza para calcular el perímetro (circunferencia) de un círculo.
    // Fórmula: Perímetro = $2 * \pi * radio$
    public double CalcularPerimetro()
    {
        return 2 * Math.PI * _radio;
    }
}

// Definición de la clase para la figura geométrica Rectángulo
public class Rectangulo
{
    // Encapsulación de los datos primitivos para la base y la altura
    // El tipo 'double' se usa para manejar valores decimales para las dimensiones.
    private double _base;
    private double _altura;

    // Constructor de la clase Rectangulo
    // Inicializa el objeto Rectangulo con una base y una altura dadas.
    public Rectangulo(double baseRectangulo, double alturaRectangulo)
    {
        _base = baseRectangulo;
        _altura = alturaRectangulo;
    }

    // Propiedad (Getter) para acceder a la base.
    public double Base
    {
        get { return _base; }
    }

    // Propiedad (Getter) para acceder a la altura.
    public double Altura
    {
        get { return _altura; }
    }

    // CalcularArea es una función que devuelve un valor double.
    // Se utiliza para calcular el área de un rectángulo.
    // Fórmula: Área = base * altura
    public double CalcularArea()
    {
        return _base * _altura;
    }

    // CalcularPerimetro es una función que devuelve un valor double.
    // Se utiliza para calcular el perímetro de un rectángulo.
    // Fórmula: Perímetro = $2 * (base + altura)$
    public double CalcularPerimetro()
    {
        return 2 * (_base + _altura);
    }
}

// Clase principal para la ejecución del programa
public class Program
{
    // Método principal donde comienza la ejecución del programa
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Cálculo de Círculo ---");
        
        // Crear una instancia de Circulo con radio 5.0
        Circulo miCirculo = new Circulo(5.0);
        
        // Mostrar el radio del círculo
        Console.WriteLine($"Radio del Círculo: {miCirculo.Radio}");
        
        // Calcular e imprimir el área del círculo
        double areaCirculo = miCirculo.CalcularArea();
        Console.WriteLine($"Área del Círculo: {areaCirculo:F2}"); // :F2 para mostrar solo dos decimales
        
        // Calcular e imprimir el perímetro del círculo
        double perimetroCirculo = miCirculo.CalcularPerimetro();
        Console.WriteLine($"Perímetro del Círculo: {perimetroCirculo:F2}");
        
        Console.WriteLine("\n--- Cálculo de Rectángulo ---");
        
        // Crear una instancia de Rectangulo con base 10.0 y altura 4.5
        Rectangulo miRectangulo = new Rectangulo(10.0, 4.5);
        
        // Mostrar la base y la altura del rectángulo
        Console.WriteLine($"Base del Rectángulo: {miRectangulo.Base}");
        Console.WriteLine($"Altura del Rectángulo: {miRectangulo.Altura}");
        
        // Calcular e imprimir el área del rectángulo
        double areaRectangulo = miRectangulo.CalcularArea();
        Console.WriteLine($"Área del Rectángulo: {areaRectangulo:F2}");
        
        // Calcular e imprimir el perímetro del rectángulo
        double perimetroRectangulo = miRectangulo.CalcularPerimetro();
        Console.WriteLine($"Perímetro del Rectangulo: {perimetroRectangulo:F2}");
    }
}