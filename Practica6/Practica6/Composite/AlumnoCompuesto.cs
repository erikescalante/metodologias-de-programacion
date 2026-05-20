using Practica6.Adapter;
using Practica6.Strategy;

namespace Practica6.Composite;

public class AlumnoCompuesto : IAlumno
{
    //variables
    private readonly List<IAlumno> _hijos = [];
    private static readonly Random Random = new Random();
    
    //methods 
    public void AgregarHijo(IAlumno a) => _hijos.Add(a); 
    
    public void QuitarHijo(IAlumno a) => _hijos.Remove(a);

    public IReadOnlyCollection<IAlumno> ObtenerHijos() => _hijos.AsReadOnly();
    
    //methods by IAlumno interface 
    public string GetNombre()
    {
        var nombres = "";
        
        foreach (var a in _hijos) 
            nombres += $"{a.GetNombre()}\n\t";
        
        return nombres;
    }

    public string GetApellido()
    {
        var apellidos = "";
        
        foreach (var a in _hijos) 
            apellidos += $"{a.GetApellido()}\n\t";
        
        return apellidos;
    }
    
    public int ResponderPregunta(int pregunta)
    {
        var respuestas = new int[3];
        var respuestaMasVotada = new List<(int resp, int cantVotos)>();

        foreach (var h in _hijos)
        {
            var respuesta = h.ResponderPregunta(pregunta);
            switch (respuesta)
            {
                case 0 : { respuestas[0]++; break; }
                case 1 : { respuestas[1]++; break; }
                case 2 : { respuestas[2]++; break; }
            }
        }

        for (var i = 0; i < 3; i++)
        {
            if (i == 0) respuestaMasVotada = [(0, respuestas[0])];
            else
            {
                if (i == 1)
                {
                    if(respuestas[1] > respuestaMasVotada[0].cantVotos) respuestaMasVotada = [(1, respuestas[1])];
                    else if(respuestas[1] == respuestaMasVotada[0].cantVotos) respuestaMasVotada.Add((1, respuestas[1]));
                }
                else
                {
                    if (respuestas[2] > respuestaMasVotada[0].cantVotos) respuestaMasVotada = [(2, respuestas[2])];
                    else if (respuestas[2] == respuestaMasVotada[0].cantVotos) respuestaMasVotada.Add((2, respuestas[2])); 
                }
            }
        }

        var respuestaFinal = respuestaMasVotada[Random.Next(0, respuestaMasVotada.Count - 1)];
        Console.WriteLine($"La respuesta más votada fue la nro {respuestaFinal.resp} con {respuestaFinal.cantVotos} votos");
        return respuestaFinal.cantVotos;
    }
    
    public void SetCalificacion(decimal calificacion)
    {
        foreach (var a in _hijos) a.SetCalificacion(calificacion);
    }
    
    public IComparacion SetEstrategia(IComparacion estrategia)
    {
        foreach (var a in _hijos) 
            a.SetEstrategia(estrategia);
        
        return estrategia;
    }
    
    public decimal GetPromedio()
    {
        if (_hijos.Count == 0) return 0;

        decimal sumaPromedios = 0;
        
        foreach (var h in _hijos) 
            sumaPromedios += h.GetPromedio();
        
        return sumaPromedios / _hijos.Count;
    }

    public string MostrarCalificacion()
    {
        var calificaciones = "";
        
        foreach (var a in _hijos) 
            calificaciones += $"{a.GetCalificacion()}\n";
        
        return calificaciones;
    }
    
    public bool SosIgual(Comparable elem)
    {
        foreach (var a in _hijos) 
            if (a.SosIgual(elem)) return true;
        
        return false;
    }

    public bool SosMenor(Comparable elem)
    {
        foreach (var a in _hijos) 
            if (a.SosMenor(elem)) return false;
        
        return true;
    }

    public bool SosMayor(Comparable elem)
    {
        foreach (var a in _hijos) 
            if (a.SosMayor(elem)) return false;
        
        return true;
    }
    
    public int GetDni() => -1;

    public decimal GetCalificacion() => -1;
    
    public int GetLegajo() => -1;
}