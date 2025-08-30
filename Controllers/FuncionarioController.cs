using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using TrilhaNetAzureDesafio.Context;
using TrilhaNetAzureDesafio.Models;

namespace TrilhaNetAzureDesafio.Controllers;

[ApiController]
[Route("[controller]")]
public class FuncionarioController : ControllerBase
{
    private readonly RHContext _context;
    private readonly string _connectionString;
    private readonly string _tableName;

    public FuncionarioController(RHContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetValue<string>("ConnectionStrings:SAConnectionString") 
            ?? throw new ArgumentNullException(nameof(configuration), "SAConnectionString não configurada");
        _tableName = configuration.GetValue<string>("ConnectionStrings:AzureTableName") 
            ?? throw new ArgumentNullException(nameof(configuration), "AzureTableName não configurada");
    }

    private TableClient GetTableClient()
    {
        try
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new ArgumentException("Connection string do Azure Table Storage não configurada");

            if (string.IsNullOrEmpty(_tableName))
                throw new ArgumentException("Nome da tabela do Azure Table Storage não configurado");

            var serviceClient = new TableServiceClient(_connectionString);
            var tableClient = serviceClient.GetTableClient(_tableName);

            tableClient.CreateIfNotExists();
            return tableClient;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao conectar com Azure Table Storage: {ex.Message}");
        }
    }

    [HttpGet]
    public IActionResult ObterTodos()
    {
        try
        {
            var funcionarios = _context.Funcionarios.ToList();
            return Ok(funcionarios);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    public IActionResult ObterPorId(int id)
    {
        try
        {
            var funcionario = _context.Funcionarios.Find(id);

            if (funcionario == null)
                return NotFound();

            return Ok(funcionario);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
        }
    }

    [HttpPost]
    public IActionResult Criar([FromBody] Funcionario funcionario)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            _context.Funcionarios.Add(funcionario);
            _context.SaveChanges();

            var tableClient = GetTableClient();
            var funcionarioLog = new FuncionarioLog(funcionario, TipoAcao.Inclusao, funcionario.Departamento, Guid.NewGuid().ToString());

            tableClient.UpsertEntity(funcionarioLog);

            return CreatedAtAction(nameof(ObterPorId), new { id = funcionario.Id }, funcionario);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, [FromBody] Funcionario funcionario)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var funcionarioBanco = _context.Funcionarios.Find(id);

            if (funcionarioBanco == null)
                return NotFound();

            funcionarioBanco.Nome = funcionario.Nome;
            funcionarioBanco.Endereco = funcionario.Endereco;
            funcionarioBanco.Ramal = funcionario.Ramal;
            funcionarioBanco.EmailProfissional = funcionario.EmailProfissional;
            funcionarioBanco.Departamento = funcionario.Departamento;
            funcionarioBanco.Salario = funcionario.Salario;
            funcionarioBanco.DataAdmissao = funcionario.DataAdmissao;

            _context.Funcionarios.Update(funcionarioBanco);
            _context.SaveChanges();

            var tableClient = GetTableClient();
            var funcionarioLog = new FuncionarioLog(funcionarioBanco, TipoAcao.Atualizacao, funcionarioBanco.Departamento, Guid.NewGuid().ToString());

            tableClient.UpsertEntity(funcionarioLog);

            return Ok(funcionarioBanco);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Deletar(int id)
    {
        try
        {
            var funcionarioBanco = _context.Funcionarios.Find(id);

            if (funcionarioBanco == null)
                return NotFound();

            _context.Funcionarios.Remove(funcionarioBanco);
            _context.SaveChanges();

            var tableClient = GetTableClient();
            var funcionarioLog = new FuncionarioLog(funcionarioBanco, TipoAcao.Remocao, funcionarioBanco.Departamento, Guid.NewGuid().ToString());

            tableClient.UpsertEntity(funcionarioLog);

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
        }
    }
}
