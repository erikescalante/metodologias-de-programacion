namespace GolAhora.Models.Usuarios;

public class Genero(int id, string genero)
{
    public int IdGenero { get; set; } = id;
    public string Tipo { get; set; } = genero;
}