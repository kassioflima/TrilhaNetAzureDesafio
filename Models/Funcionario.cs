using System.ComponentModel.DataAnnotations;

namespace TrilhaNetAzureDesafio.Models
{
    public class Funcionario
    {
        public Funcionario() { }

        public Funcionario(int id, string nome, string endereco, string ramal, string emailProfissional, string departamento, decimal salario, DateTime dataAdmissao)
        {
            Id = id;
            Nome = nome;
            Endereco = endereco;
            Ramal = ramal;
            EmailProfissional = emailProfissional;
            Departamento = departamento;
            Salario = salario;
            DataAdmissao = dataAdmissao;
        }

        public int Id { get; set; }
        
        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres")]
        public string Nome { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Endereço é obrigatório")]
        [StringLength(200, ErrorMessage = "Endereço deve ter no máximo 200 caracteres")]
        public string Endereco { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Ramal é obrigatório")]
        [StringLength(10, ErrorMessage = "Ramal deve ter no máximo 10 caracteres")]
        public string Ramal { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Email profissional é obrigatório")]
        [EmailAddress(ErrorMessage = "Email profissional deve ser um email válido")]
        [StringLength(100, ErrorMessage = "Email profissional deve ter no máximo 100 caracteres")]
        public string EmailProfissional { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Departamento é obrigatório")]
        [StringLength(50, ErrorMessage = "Departamento deve ter no máximo 50 caracteres")]
        public string Departamento { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Salário é obrigatório")]
        [Range(0, double.MaxValue, ErrorMessage = "Salário deve ser maior que zero")]
        public decimal Salario { get; set; }
        
        public DateTime? DataAdmissao { get; set; }
    }
}