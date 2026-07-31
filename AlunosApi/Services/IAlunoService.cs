using AlunosApi.Models;

namespace AlunosApi.Services
{
    public interface IAlunoService
    {
        //retornar alunos
        Task<IEnumerable<Aluno>> GetAlunos();

        //retornar alunos pelo id
        Task<Aluno> GetAlunoById(int id);

        //retornar aluno pelo nome
        Task<IEnumerable<Aluno>> GetAlunosByNome(string nome);
        Task CreateAluno(Aluno aluno);
        Task UpdateAluno(Aluno aluno);
        Task DeleteAluno(Aluno aluno);


    }
}
