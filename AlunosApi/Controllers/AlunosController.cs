using AlunosApi.Models;
using AlunosApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AlunosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunosController : ControllerBase
    {
        private IAlunoService _alunoService;

        public AlunosController(IAlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpGet]
        //lista de alunos existentes
        public async Task<ActionResult<IAsyncEnumerable<Aluno>>> GetAlunos()
        {
            try
            {
                var alunos = await _alunoService.GetAlunos();
                return Ok(alunos);
            }
            catch
            {
                //return BadRequest("Request Inválido")
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro ao obter alunos");
            }
        }

        //lista de alunos por nome
        [HttpGet("nome")]
        public async Task<ActionResult<IAsyncEnumerable<Aluno>>> GetAlunosByNome(string nome)
        {
            try
            {
                var alunos = await _alunoService.GetAlunosByNome(nome);
                if(alunos == null || !alunos.Any())
                {
                    return NotFound($"Nenhum aluno encontrado com o nome '{nome}'.");
                }

                return Ok(alunos);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro ao obter alunos");
            }
        }

        //listar alunos pelo Id
        [HttpGet("{id:int}", Name="GetAluno")]
        public async Task<ActionResult<Aluno>> GetAlunoById(int id)
        {
            try
            {
                var aluno = await _alunoService.GetAlunoById(id);
                if(aluno == null)
                {
                    return NotFound($"Aluno com ID {id} não encontrado.");
                }

                return Ok(aluno);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro ao obter aluno");
            }
        }

        // create aluno
        [HttpPost]
        public async Task<ActionResult> Create(Aluno aluno)
        {
            try
            {
                await _alunoService.CreateAluno(aluno);
                return CreatedAtRoute("GetAluno", new { id = aluno.Id }, aluno);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro ao criar aluno");
            }
        }

        //editar aluno
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, Aluno aluno)
        {
            try
            {
                if (id != aluno.Id)
                {
                    return BadRequest("ID do aluno não corresponde.");
                }

                await _alunoService.UpdateAluno(aluno);
                return Ok($"Aluno com ID {id} atualizado com sucesso.");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro ao atualizar aluno");
            }
        }

        //deletar aluno
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var aluno = await _alunoService.GetAlunoById(id);
                if (aluno == null)
                {
                    return NotFound($"Aluno com ID {id} não encontrado.");
                }
                await _alunoService.DeleteAluno(aluno);
                return Ok($"Aluno com ID {id} deletado com sucesso.");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Erro ao deletar aluno");
            }
        }
    }
}
