using APIEscolaNovo.Contexts;
using APIEscolaNovo.Interfaces;
using APIEscolaNovo.Models;

namespace APIEscolaNovo.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {

        private readonly EscolaContext _context;

        public UsuarioRepository(EscolaContext context)
        {
            _context = context;
        }
        public Usuario? BuscarPorEmaileSenha(string email, string senha)
        {
            return _context.Usuario.FirstOrDefault(u => u.Email == email && u.Senha == senha);
        }
    }
}
