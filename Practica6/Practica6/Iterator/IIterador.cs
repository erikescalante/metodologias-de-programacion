namespace Practica6.Iterator;

public interface IIterador
{
    void Primero();
    Comparable? Actual();
    void Siguiente();
    bool Fin();
}