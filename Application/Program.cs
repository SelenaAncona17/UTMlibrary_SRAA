using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Application
{
    class Program
    {
        static List<Libro> libros = new List<Libro>();

        static void Main(string[] args)
        {
            InicializarDatos();

            while (true)
            {
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Obtener todos los libros de si-fi");
                Console.WriteLine("2. Obtener todos los libros de Octavio Paz");
                Console.WriteLine("3. Obtener todos los escritores colombianos");
                Console.WriteLine("4. Obtener todos los autores que escriben novelas románticas");
                Console.WriteLine("5. Agregar un libro");
                Console.WriteLine("6. Salir");

                string opcion = Console.ReadLine() ?? string.Empty;

                switch (opcion)
                {
                    case "1":
                        ObtenerLibrosCienciaFiccion();
                        break;
                    case "2":
                        ObtenerLibrosOctavioPaz();
                        break;
                    case "3":
                        ObtenerEscritoresColombianos();
                        break;
                    case "4":
                        ObtenerAutoresNovelasRomanticas();
                        break;
                    case "5":
                        AgregarLibro();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }
            }
        }

        static void InicializarDatos()
        {
            var autor1 = new Autor { Nombre = "Gabriel Garcia Marquez", PaisDeOrigen = "Colombia", AnioDeNacimiento = 1927 };
            var autor2 = new Autor { Nombre = "Octavio Paz", PaisDeOrigen = "Mexico", AnioDeNacimiento = 1914 };
            var autor3 = new Autor { Nombre = "Isaac Asimov", PaisDeOrigen = "Rusia", AnioDeNacimiento = 1920 };
            var autor4 = new Autor { Nombre = "Jane Austen", PaisDeOrigen = "Reino Unido", AnioDeNacimiento = 1775 };

            libros.Add(new Libro
            {
                Nombre = "Cien años de soledad",
                ISBN = "978-0307474728",
                Genero = "Realismo mágico",
                AnioPublicacion = 1967,
                Editorial = "Sudamericana",
                Autores = new List<Autor> { autor1 }
            });

            libros.Add(new Libro
            {
                Nombre = "El laberinto de la soledad",
                ISBN = "978-9681603011",
                Genero = "Ensayo",
                AnioPublicacion = 1950,
                Editorial = "Fondo de Cultura Económica",
                Autores = new List<Autor> { autor2 }
            });

            libros.Add(new Libro
            {
                Nombre = "Yo, robot",
                ISBN = "978-0553294385",
                Genero = "Ciencia ficción",
                AnioPublicacion = 1950,
                Editorial = "Gnome Press",
                Autores = new List<Autor> { autor3 }
            });
            
            libros.Add(new Libro
            {
                Nombre = "Fundación",
                ISBN = "978-0553803719",
                Genero = "Ciencia ficción",
                AnioPublicacion = 1951,
                Editorial = "Gnome Press",
                Autores = new List<Autor> { autor3 }
            });

            libros.Add(new Libro
            {
                Nombre = "Orgullo y prejuicio",
                ISBN = "978-0141439518",
                Genero = "Novela romántica",
                AnioPublicacion = 1813,
                Editorial = "T. Egerton, Whitehall",
                Autores = new List<Autor> { autor4 }
            });
        }

        static void ObtenerLibrosCienciaFiccion()
        {
            var librosSciFi = libros.Where(l => l.Genero.Equals("Ciencia ficción", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine("\nLibros de Ciencia Ficción:");
            foreach (var libro in librosSciFi)
            {
                Console.WriteLine($"- {libro.Nombre}");
            }
            Console.WriteLine();
        }

        static void ObtenerLibrosOctavioPaz()
        {
            var librosOctavioPaz = libros.Where(l => l.Autores != null && l.Autores.Any(a => string.Equals(a.Nombre, "Octavio Paz", StringComparison.OrdinalIgnoreCase)));
            Console.WriteLine("\nLibros de Octavio Paz:");
            foreach (var libro in librosOctavioPaz)
            {
                Console.WriteLine($"- {libro.Nombre}");
            }
            Console.WriteLine();
        }

        static void ObtenerEscritoresColombianos()
        {
            var escritoresColombianos = libros.Where(l => l.Autores != null)
                                                .SelectMany(l => l.Autores)
                                                .Where(a => a.PaisDeOrigen != null && a.PaisDeOrigen.Equals("Colombia", StringComparison.OrdinalIgnoreCase) && a.Nombre != null)
                                                .Select(a => a.Nombre ?? string.Empty)
                                                .Distinct();
            
            Console.WriteLine("\nEscritores colombianos:");
            foreach (var nombre in escritoresColombianos)
            {
                Console.WriteLine($"- {nombre}");
            }
            Console.WriteLine();
        }

        static void ObtenerAutoresNovelasRomanticas()
        {
            var autoresRomance = libros.Where(l => l.Genero != null && l.Genero.Equals("Novela romántica", StringComparison.OrdinalIgnoreCase) && l.Autores != null)
                                         .SelectMany(l => l.Autores)
                                         .Where(a => a.Nombre != null)
                                         .Select(a => a.Nombre ?? string.Empty)
                                         .Distinct();

            Console.WriteLine("\nAutores de novelas románticas:");
            foreach (var nombre in autoresRomance)
            {
                Console.WriteLine($"- {nombre}");
            }
            Console.WriteLine();
        }

        static void AgregarLibro()
        {
            Console.WriteLine("\nAgregar nuevo libro:");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("ISBN: ");
            string isbn = Console.ReadLine() ?? string.Empty;

            Console.Write("Género: ");
            string genero = Console.ReadLine() ?? string.Empty;

            Console.Write("Año de publicación: ");
            int.TryParse(Console.ReadLine(), out int anio);

            Console.Write("Editorial: ");
            string editorial = Console.ReadLine() ?? string.Empty;
            
            var nuevoLibro = new Libro
            {
                Nombre = nombre,
                ISBN = isbn,
                Genero = genero,
                AnioPublicacion = anio,
                Editorial = editorial,
                Autores = new List<Autor>()
            };

            Console.Write("Número de autores: ");
            int.TryParse(Console.ReadLine(), out int numAutores);

            for (int i = 0; i < numAutores; i++)
            {
                Console.WriteLine($"\nDatos del autor {i + 1}:");
                Console.Write("Nombre: ");
                string nombreAutor = Console.ReadLine() ?? string.Empty;
                
                Console.Write("País de origen: ");
                string pais = Console.ReadLine() ?? string.Empty;

                Console.Write("Año de nacimiento: ");
                int.TryParse(Console.ReadLine(), out int anioNacimiento);

                if (nuevoLibro.Autores != null)
                {
                    nuevoLibro.Autores.Add(new Autor { Nombre = nombreAutor, PaisDeOrigen = pais, AnioDeNacimiento = anioNacimiento });
                }
            }

            libros.Add(nuevoLibro);
            Console.WriteLine("\nLibro agregado exitosamente!\n");
        }
    }
}
