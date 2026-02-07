using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

// ==================================================
// TIPOS DE DATOS
// ==================================================
Console.WriteLine("TIPOS DE DATOS:");

int numero = 10;

Console.WriteLine(numero.GetType() + " " + numero);

double numeroDouble = 12.21;
Console.WriteLine(numeroDouble.GetType() + " " + numeroDouble);
string cadena = "holaaa";
Console.WriteLine(cadena.GetType() + " " + cadena);
char caracter = 'a';
Console.WriteLine(caracter.GetType() + " " + caracter);
bool booleano = true;
Console.WriteLine(booleano.GetType() + " " + booleano);
var varEjemplo = false; // var es una variable de tipo implícito que toma el tipo de dato asignado
                        // en el momento de la declaración y no puede cambiarse posteriormente.
// ✖️✖️  varEjemplo = "hola"; ✖️✖️  -> tipo de dato ya asignado a bool
Console.WriteLine(varEjemplo.GetType() + " " + varEjemplo);
dynamic datoDinamico = 100; // dynamic es una variable de tipo dinámico que puede cambiar de tipo en tiempo de ejecución
Console.WriteLine("Dato Dinamico: ");
Console.WriteLine(datoDinamico.GetType() + " " + datoDinamico);
datoDinamico = "Ahora soy un string";
Console.WriteLine(datoDinamico.GetType() + " " + datoDinamico);

Console.WriteLine("--------------------------");

// ==================================================
// FUNCIONES
// ==================================================

Console.WriteLine("FUNCIONES:");
Sumar(100, 34);
Console.WriteLine(Multiplicar(5, 5));
Console.WriteLine("--------------------------");


static void Sumar(int a, int b)
{
    Console.WriteLine(a + b);
}

static int Multiplicar(int a, int b)
{
    return a * b;
}

// ==================================================
// IF
// ==================================================

Console.WriteLine("IF:");
string nombre = "SEBASTIAN";
string nombreMinus = nombre.ToLower();

if (nombreMinus == "sebastian")
    Console.WriteLine("NOMBRE IGUAL");
else
    Console.WriteLine("Nombre No Igual");

Console.WriteLine(nombreMinus);
Console.WriteLine("--------------------------");

// ==================================================
// ARRAYS
// ==================================================

Console.WriteLine("ARRAYS:");

string[] nombres = { "juan", "pedro", "Hernan" };

for (int i = 0; i < nombres.Length; i++)
    Console.WriteLine(nombres[i]);

Console.WriteLine("--------------------------");

// ==================================================
// LISTAS Y FOREACH
// Las listas son colecciones dinámicas que pueden crecer y reducirse en tamaño según sea necesario.
// Foreach es una estructura de control que permite iterar sobre los elementos de una colección de manera sencilla.
// ==================================================

Console.WriteLine("LISTAS:");

List<int> lista = new() { 1, 2, 3 };
Console.WriteLine(lista.Count);

List<string> palabras = new()
{
    "Hola", "Mundo", "!", "Cómo", "Estás", "?"
};

foreach (string p in palabras)
    Console.WriteLine(p);

// Metodos comunes de List: Add, Remove, Clear, Contains, IndexOf, Insert, Count, Sort


Console.WriteLine("--------------------------");

// ==================================================
// OBJETOS Y CLASES
// ==================================================

Console.WriteLine("OBJETOS Y CLASES:");
Ejemplo ejemplo = new(10, "Pedro");
ejemplo.MetodoEjemplo();
ejemplo.Total = 20;
Console.WriteLine("Total modificado: " + ejemplo.Total);

Console.WriteLine("--------------------------");

Persona persona = new("Juan", 30);
Console.WriteLine(persona.Nombre);
Console.WriteLine("Nombre por método: " + persona.GetNombre());

Console.WriteLine("--------------------------");

// ==================================================
// SOBRECARGA DE MÉTODOS
// Sobrecarga de métodos permite definir múltiples métodos con el mismo nombre pero con diferentes listas de parámetros dentro de la misma clase.
// ==================================================

Console.WriteLine("SOBRECARGA:");

Matematica matematica = new();
int[] numeros = { 1, 2, 3, 4, 5 };

Console.WriteLine(matematica.Sumar(2, 3));
Console.WriteLine(matematica.Sumar(numeros));
Console.WriteLine(matematica.Sumar("10", "10"));

Console.WriteLine("--------------------------");

// ==================================================
// SOBRESCRITURA DE MÉTODOS
// La sobreescritura de métodos permite que una clase derivada proporcione una implementación específica de un método que ya está definido en su clase base.
// ==================================================

Console.WriteLine("SOBRESCRITURA:");


B b = new();
Console.WriteLine(b.Saludar());

Venta venta = new(5);
venta.AgregarMonto(100);
venta.AgregarMonto(200);
venta.AgregarMonto(47);
venta.AgregarMonto(1);
venta.AgregarMonto(2);

Console.WriteLine(venta.ObtenerTotal());

VentaConImpuesto ventaImp = new(5, 1.21m);
ventaImp.AgregarMonto(100);
ventaImp.AgregarMonto(200);
ventaImp.AgregarMonto(47);
ventaImp.AgregarMonto(1);
ventaImp.AgregarMonto(2);

Console.WriteLine(ventaImp.ObtenerTotal());

Console.WriteLine("--------------------------");

// ==================================================
// STATIC
// Static se utiliza para definir miembros que pertenecen a la clase en sí misma en lugar de a instancias específicas de la clase.
// ==================================================
Console.WriteLine("STATIC:");
new PersonaStatic();
new PersonaStatic();
new PersonaStatic();
new PersonaStatic();

Console.WriteLine(PersonaStatic.ObtenerContador());

Console.WriteLine("--------------------------");

// ==================================================
// JSON
// JSON (JavaScript Object Notation) es un formato ligero de intercambio de datos que es fácil de leer y escribir para los humanos, y fácil de analizar y generar para las máquinas.
// jsonSerializer es una clase en .NET que proporciona funcionalidades para serializar objetos a JSON y deserializar JSON a objetos.
// ==================================================
Console.WriteLine("JSON:");
Chile chile = new("Picantovich", 10);
string json = JsonSerializer.Serialize(chile);
Console.WriteLine(json);

Chile picante = JsonSerializer.Deserialize<Chile>(json)!;
Console.WriteLine(picante.Nombre + " " + picante.NivelPicante);

Console.WriteLine("--------------------------");


// ==================================================
// TIPOS ANONIMOS
// Los tipos anónimos permiten crear objetos sin definir explícitamente una clase para ellos.
// ==================================================
Console.WriteLine("Tipos Anónimos:");
var sebastian = new { Nombre = "Sebastian", Edad = 28 };
Console.WriteLine(sebastian.Nombre.GetType());
Console.WriteLine(sebastian.Edad.GetType());
// ✖️ sebastian.Nombre = "sebastian"; -> Los tipos anónimos son inmutables

Console.WriteLine("--------------------------");

// ==================================================
// TUPLAS
// Las tuplas son estructuras de datos que permiten agrupar múltiples valores en un solo objeto.
// ==================================================

Console.WriteLine("Tuplas:");

(int precio, string tipo) producto = (1000, "Televisor");

Console.WriteLine($" precio: {producto.precio}, tipo: {producto.tipo}");


(string, int, bool) personaTupla = ("Juan", 30, true);
var (_, edad, _) = personaTupla;
Console.WriteLine($"Edad: {edad}");

Console.WriteLine("--------------------------");


// ==================================================
// EXCEPCIONES
// Las excepciones son eventos que ocurren durante la ejecución de un programa que interrumpen el flujo normal de las instrucciones.
// ==================================================
Console.WriteLine("Excepciones:");

try
{
    string contenido = File.ReadAllText(@"C:\Users\Admin\Desktop\Programacion\prueba.txt");
    Console.WriteLine(contenido);

    string contenido2 = File.ReadAllText(@"C:\Users\Admin\Desktop\Programacion\prueba2.txt");
    Console.WriteLine(contenido2);
}
catch (Exception ex)
{
    Console.WriteLine("Archivo no encontrado ");
}
finally // siempre se ejecuta
{
    Console.WriteLine("Proceso finalizado");
}


Console.WriteLine("--------------------------");

// ==================================================
// LINQ
// LINQ (Language Integrated Query) es una característica de .NET que permite realizar consultas a colecciones de datos de manera sencilla y expresiva.
// ==================================================

Console.WriteLine("LINQ:");

List<Cerveza> Cervezas = new List<Cerveza> 
{
    new Cerveza()
    {
        Precio= 120, Marca="brahama"
    },
    new Cerveza()
    {
        Precio= 100, Marca="corona"
    },
    new Cerveza()
    {
        Precio= 150 , Marca="heineken"
    }
};

foreach (var C in Cervezas)
    Console.WriteLine(C);

Console.WriteLine("----------");

//select
var cervezasPrecio = from c in Cervezas
                     select new {Precio = c.Precio};

foreach (var cerveza in cervezasPrecio)
    Console.WriteLine("Precio de la cerveza: " + cerveza.Precio);
Console.WriteLine("----------");

//where

var cervezaCorona = from c in Cervezas
                    where c.Marca == "corona"
                    select c;   
foreach (var cerveza in cervezaCorona)
    Console.WriteLine("Cerveza Corona: " + cerveza);
Console.WriteLine("----------");

//orderby

var CervezasOrdenadas = from c in Cervezas
                      orderby c.Precio ascending
                      select c;
Console.WriteLine("Cervezas ordenadas por precio:");
foreach (var c in CervezasOrdenadas)
    Console.WriteLine(c);

    


// ==================================================
// CLASES
// ==================================================

class Ejemplo
{
    private int total;
    private string nombre;

    public Ejemplo(int total, string nombre)
    {
        this.total = total;
        this.nombre = nombre;
    }

    public int Total { get; set; }

    public void MetodoEjemplo()
    {
        Console.WriteLine("Hola, mundo!");
        Console.WriteLine("Total: " + total);
        Console.WriteLine("Nombre: " + nombre);
    }
}

// ------------------ HERENCIA ------------------
// La herencia es un principio fundamental de la programación orientada a objetos que permite crear una nueva clase basada en una clase existente.
class Persona
{
    protected string _nombre;
    protected int _edad;

    public Persona(string nombre, int edad)
    {
        _nombre = nombre;
        _edad = edad;
    }

    public string Nombre
    {
        get { return $"EL NOMBRE: {_nombre} edad {_edad}"; }
        set { _nombre = value; }
    }

    public string GetNombre()
    {
        return _nombre;
    }
}

class Medico : Persona
{
    private string especialidad;

    public Medico(string nombre, int edad, string especialidad)
        : base(nombre, edad)
    {
        this.especialidad = especialidad;
    }

    public string ObtenerEspecialidad()
    {
        return especialidad;
    }
}

class Dev : Persona
{
    public string Lenguaje { get; set; }

    public Dev(string nombre, int edad, string lenguaje)
        : base(nombre, edad)
    {
        Lenguaje = lenguaje;
    }
}

// ------------------ SOBRECARGA ------------------
class Matematica
{
    public int Sumar(int a, int b) => a + b;

    public int Sumar(string a, string b) => int.Parse(a) + int.Parse(b);

    public int Sumar(int[] numeros)
    {
        int total = 0;
        foreach (int n in numeros)
            total += n;

        return total;
    }
}

// ------------------ SOBRESCRITURA ------------------

class A
{
    public virtual string Saludar()
    {
        return "SOY A";
    }
}

class B : A
{
    public override string Saludar()
    {
        return base.Saludar() + " SOY B";
    }
}

// ------------------ VENTAS ------------------

class Venta
{
    protected decimal[] montos;
    protected int fin;

    public Venta(int n)
    {
        montos = new decimal[n];
        fin = 0;
    }

    public void AgregarMonto(decimal monto)
    {
        if (fin < montos.Length)
            montos[fin++] = monto;
    }

    public virtual decimal ObtenerTotal()
    {
        decimal total = 0;
        foreach (decimal m in montos)
            total += m;

        return total;
    }
}

class VentaConImpuesto : Venta
{
    private decimal impuesto;

    public VentaConImpuesto(int n, decimal impuesto) : base(n)
    {
        this.impuesto = impuesto;
    }

    public override decimal ObtenerTotal()
    {
        return base.ObtenerTotal() * impuesto;
    }
}

// ------------------ STATIC ------------------

class PersonaStatic
{
    public static int Contador = 0;

    public PersonaStatic()
    {
        Contador++;
    }

    public static string ObtenerContador()
    {
        return $"Esta clase se usó {Contador} veces";
    }
}

// ------------------ JSON ------------------

class Chile
{
    public string Nombre { get; set; }
    public int NivelPicante { get; set; }

    public Chile(string nombre, int nivelPicante)
    {
        Nombre = nombre;
        NivelPicante = nivelPicante;
    }
}

// ------------------ LINQ ------------------
class Cerveza
{
    public int Precio { get; set; }
    public string Marca { get; set; }

    public override string ToString()
    {
        return $"Precio: {Precio}, Marca: {Marca}";
    }
}