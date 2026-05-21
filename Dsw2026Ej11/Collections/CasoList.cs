using Dsw2026Ej11.Domain;
using System;
using System.Collections.Generic;
namespace Dsw2026Ej11.Collections;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{
    private List<Alumno> alumnos;

    public CasoList()
    {
        alumnos = new List<Alumno>();
    }

    public void AgregarAlumno(Alumno alumno)
    {
        alumnos.Add(alumno);
    }

    public List<Alumno> ObtenerLista()
    {
        return alumnos;
    }

    public Alumno? BuscarPorNombre(string nombre)
    {
        return alumnos.Find(a => a.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
    }

    public bool EliminarAlumno(Alumno alumno)
    {
        return alumnos.Remove(alumno);
    }

    public void EliminarEnPosicion(int indice)
    {
        if (indice >= 0 && indice < alumnos.Count)
        {
            alumnos.RemoveAt(indice);
        }
    }
}