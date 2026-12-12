using System.ComponentModel.DataAnnotations;

namespace ClinicaSolid_WebAPI.Core.Dtos
{
    public class CrearUsuarioDto
    {
        [Required(ErrorMessage ="El nombre es requerido")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage ="El apellido es requerido")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage ="El email es requerido")]
        [EmailAddress(ErrorMessage ="El email no es válido")]
        public string Email { get; set; } = string.Empty;
        
        [Required(ErrorMessage ="El teléfono es requerido")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage ="El documento es requerido")]
        public string Documento { get; set; } = string.Empty;

        [Required(ErrorMessage ="El tipo de documento es requerido")]
        public string TipoDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage ="La dirección es requerida")]               
        public string? Direccion { get; set; }  

        public DateTime? FechaRegistro { get; set; }

        [Required(ErrorMessage ="La contraseña es requerida")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage ="El rol es requerido")]
        public string Rol { get; set; } = string.Empty; 
    }
}
