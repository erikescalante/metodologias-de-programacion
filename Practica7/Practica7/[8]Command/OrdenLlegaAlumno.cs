using Practica7.Adapter;

namespace Practica7.Command;

public class OrdenLlegaAlumno(Aula aula) : IOrdenEnAula2
{
    //variables
    private readonly Aula _aula = aula;
    
    //method
    public void Ejecutar(Comparable c) => _aula.NuevoAlumno((IAlumno)c);
}