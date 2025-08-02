namespace Abarrotes.DTO
{
    public class UsuarioDTO
    {
        public string Usuario { get; set; }
        public string Correo { get; set; }
        public string Clave { get; set; }
    }

    public class LoginDTO
    {

        public string Usuario { get; set; }
        public string clave { get; set; }
    }
}
