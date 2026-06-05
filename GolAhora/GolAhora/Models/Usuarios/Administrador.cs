namespace GolAhora.Models.Usuarios;

public class Administrador : Usuario
{
    //constructor
    public Administrador(long id, string username, string lvlUsuario, DateTime fechaReg, string nom, string ape, string email, string pwd, DateTime fechaNac, string dni, string numTel, Direccion dir, int genero, int nacionalidad, Club club) 
        : base(id, username, lvlUsuario, fechaReg, nom, ape, email, pwd, fechaNac, dni, numTel, dir, genero, nacionalidad, club)
    {
    }
    
    
    //methods
    /*lógica necesaria*/
}