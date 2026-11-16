using APIEscolaNovo.Contexts;
using APIEscolaNovo.Models;
using EscolaApi.Interfaces;


namespace EscolaApi.Repositories
{
    // Responsável por se comunicar diretamente com o banco.
    // ": ICursoRepository" -> promete cumprir o contrato da Interface.
    public class CursoRepository : ICursoRepository
    {
        /*
            Injetar o Context: uma cozinha precisa do fogão (EscolaContext)
            para fazer os pratos. Em vez de criar o Context sozinha,
            ela pede no construtor e a API entrega pronto.
            Isso se chama Injeção de Dependência.

            _context - convenção do C# para campo privado da classe.
        */
        private readonly EscolaContext _context;

        // Injeção de dependência: a API entrega o EscolaContext pronto.
        public CursoRepository(EscolaContext context)
        {
            _context = context;
        }

        // INSERT INTO Curso
        public void Cadastrar(Curso curso)
        {
            _context.Curso.Add(curso);   // coloca na fila (marca para inserir)
            _context.SaveChanges();      // grava no banco
        }

        // SELECT * FROM Curso
        public List<Curso> ListarTodos()
        {
            return _context.Curso.ToList();   // ToList() -> busca todos os registros
        }

        // SELECT * FROM Curso WHERE IdCurso = @id
        public Curso? BuscarPorId(int id)
        {
            return _context.Curso.Find(id);   // Find() -> busca pela chave primária (ou null)
        }
    }
}