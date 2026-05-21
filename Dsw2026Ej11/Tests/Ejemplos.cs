using System;
using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;

internal class Ejemplos
{
    public static void EjemploList()
    {
        var casoList = new CasoList();
        var a1 = new Alumno(1, "Alejo", 8.5);
        var a2 = new Alumno(2, "Juan", 7.0);
        var a3 = new Alumno(3, "Maria", 9.0);

        //Agregar 3 alumnos a la lista
        casoList.AgregarAlumno(a1);
        casoList.AgregarAlumno(a2);
        casoList.AgregarAlumno(a3);

        //Listar por consola los alumnos
        foreach (var alumno in casoList.ObtenerLista())
        {
            Console.WriteLine(alumno);
        }

        //Buscar por nombre un alumno que exista y mostrar por consola
        var encontrado = casoList.BuscarPorNombre("Alejo");
        Console.WriteLine(encontrado);

        //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
        var noEncontrado = casoList.BuscarPorNombre("Pedro");
        if (noEncontrado == null)
        {
            Console.WriteLine("No existe");
        }
        else
        {
            Console.WriteLine(noEncontrado);
        }

        //Eliminar un alumno y listar por consola los alumnos
        casoList.EliminarAlumno(a2);
        foreach (var alumno in casoList.ObtenerLista())
        {
            Console.WriteLine(alumno);
        }

        //Eliminar el primer elemento de la lista y listar por consola los alumnos
        casoList.EliminarEnPosicion(0);
        foreach (var alumno in casoList.ObtenerLista())
        {
            Console.WriteLine(alumno);
        }
    }

    public static void EjemploDictionary()
    {
        var casoDict = new CasoDictionary();
        var a1 = new Alumno(1, "Alejo", 8.5);
        var a2 = new Alumno(2, "Juan", 7.0);
        var a3 = new Alumno(3, "Maria", 9.0);

        //Agregar 3 alumnos al diccionario
        casoDict.AgregarAlumno(a1);
        casoDict.AgregarAlumno(a2);
        casoDict.AgregarAlumno(a3);

        //Listar por consola los alumnos
        foreach (var kvp in casoDict.ObtenerDiccionario())
        {
            Console.WriteLine(kvp.Value);
        }

        //Buscar un alumno por clave y mostrar por consola
        var encontrado = casoDict.BuscarPorClave(1);
        Console.WriteLine(encontrado);

        //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
        var noEncontrado = casoDict.BuscarPorClave(99);
        if (noEncontrado == null)
        {
            Console.WriteLine("No existe");
        }
        else
        {
            Console.WriteLine(noEncontrado);
        }

        //Eliminar un alumno por clave y listar por consola los alumnos
        casoDict.EliminarPorClave(2);
        foreach (var kvp in casoDict.ObtenerDiccionario())
        {
            Console.WriteLine(kvp.Value);
        }
    }

    public static void EjemploLinq()
    {
        //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
        var casoLinq = new CasoLinq();
        casoLinq.AgregarLibro(new Libro(10, "Libro A", 1500m));
        casoLinq.AgregarLibro(new Libro(20, "Libro B", 3500m));
        casoLinq.AgregarLibro(new Libro(5, "Libro C", 2000m));

        Console.WriteLine(casoLinq.GetPrimero());
        Console.WriteLine(casoLinq.GetUltimo());
        Console.WriteLine(casoLinq.GetTotalPrecios());
        Console.WriteLine(casoLinq.GetPromedioPrecios());

        foreach (var libro in casoLinq.GetListById())
        {
            Console.WriteLine(libro);
        }

        foreach (var libroStr in casoLinq.GetLibros())
        {
            Console.WriteLine(libroStr);
        }

        Console.WriteLine(casoLinq.GetMayorPrecio());
        Console.WriteLine(casoLinq.GetMenorPrecio());

        foreach (var libro in casoLinq.GetMayorPromedio())
        {
            Console.WriteLine(libro);
        }

        foreach (var libro in casoLinq.GetOrdenadosPorTituloDesc())
        {
            Console.WriteLine(libro);
        }
    }
}