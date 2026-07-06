using ProyectoBiblioteca;
using System;
using System.Collections.Generic;
using System.IO;

public class Funciones
{
    // Lista donde se almacenan los libros
    public static List<Libro> libros = new List<Libro>();
    /// <summary>
    /// Registra un nuevo libro.
    /// </summary>
    public static void RegistrarLibro()
    {
        Libro libro = new Libro();

        Console.Write("Código: ");
        libro.Codigo = int.Parse(Console.ReadLine());

        Console.Write("Título: ");
        libro.Titulo = Console.ReadLine();

        Console.Write("Autor: ");
        libro.Autor = Console.ReadLine();

        Console.Write("Año de publicación: ");
        libro.Anio = int.Parse(Console.ReadLine());

        libros.Add(libro);

        Console.WriteLine("Libro registrado correctamente.");
    }

    /// <summary>
    /// Muestra todos los libros.
    /// </summary>
    public static void MostrarLibros()
    {
        if (libros.Count == 0)
        {
            Console.WriteLine("No existen libros registrados.");
            return;
        }

        Console.WriteLine("===== LISTA DE LIBROS =====");

        foreach (Libro libro in libros)
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Código: " + libro.Codigo);
            Console.WriteLine("Título: " + libro.Titulo);
            Console.WriteLine("Autor: " + libro.Autor);
            Console.WriteLine("Año: " + libro.Anio);
        }
    }

    /// <summary>
    /// Busca un libro por título.
    /// </summary>
    public static void BuscarLibro()
    {
        Console.Write("Ingrese el título: ");
        string buscar = Console.ReadLine();

        bool encontrado = false;

        foreach (Libro libro in libros)
        {
            if (libro.Titulo.ToLower() == buscar.ToLower())
            {
                Console.WriteLine("Libro encontrado");
                Console.WriteLine("Código: " + libro.Codigo);
                Console.WriteLine("Autor: " + libro.Autor);
                Console.WriteLine("Año: " + libro.Anio);

                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("Libro no encontrado.");
        }
    }

    /// <summary>
    /// Guarda los libros en un archivo de texto.
    /// </summary>
    public static void GuardarArchivo()
    {
        StreamWriter escritor = new StreamWriter("libros.txt");

        foreach (Libro libro in libros)
        {
            escritor.WriteLine(libro.Codigo + "," +
                               libro.Titulo + "," +
                               libro.Autor + "," +
                               libro.Anio);
        }

        escritor.Close();

        Console.WriteLine("Archivo guardado correctamente.");
    }

    /// <summary>
    /// Lee el archivo de texto.
    /// </summary>
    public static void LeerArchivo()
    {
        if (!File.Exists("libros.txt"))
        {
            Console.WriteLine("No existe el archivo.");
            return;
        }

        StreamReader lector = new StreamReader("libros.txt");

        string linea;

        Console.WriteLine("===== CONTENIDO DEL ARCHIVO =====");

        while ((linea = lector.ReadLine()) != null)
        {
            Console.WriteLine(linea);
        }

        lector.Close();
    }

    /// <summary>
    /// Muestra el menú.
    /// </summary>
    public static void MostrarMenu()
    {
        Console.WriteLine("===============================");
        Console.WriteLine(" SISTEMA DE BIBLIOTECA");
        Console.WriteLine("===============================");
        Console.WriteLine("1. Registrar libro");
        Console.WriteLine("2. Mostrar libros");
        Console.WriteLine("3. Buscar libro");
        Console.WriteLine("4. Guardar archivo");
        Console.WriteLine("5. Leer archivo");
        Console.WriteLine("6. Salir");
        Console.Write("Seleccione una opción: ");
    }
}

class Program
{
    static void Main(string[] args)
    {
        int opcion;

        do
        {
            Funciones.MostrarMenu();

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Funciones.RegistrarLibro();
                    break;

                case 2:
                    Funciones.MostrarLibros();
                    break;

                case 3:
                    Funciones.BuscarLibro();
                    break;

                case 4:
                    Funciones.GuardarArchivo();
                    break;

                case 5:
                    Funciones.LeerArchivo();
                    break;

                case 6:
                    Console.WriteLine("Gracias por utilizar el sistema.");
                    break;

                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }

        } while (opcion != 6);
    }
}