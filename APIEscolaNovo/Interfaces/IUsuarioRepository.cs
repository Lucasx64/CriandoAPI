using APIEscolaNovo.Models;

namespace APIEscolaNovo.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario? BuscarPorEmaileSenha(string email, string senha);





    }
}
