using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string cargo { get; set; } = string.Empty;
        public bool Ativo { get; set; } = false;
    }
}