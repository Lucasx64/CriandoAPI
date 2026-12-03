using APIEscolaNovo.DTO;
using APIEscolaNovo.Interfaces;
using APIEscolaNovo.Models;
using EscolaApi.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace APIEscolaNovo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        // Injeção de dependência: a API entrega o CursoRepository
        // (Por causa do AddScoped do passo 11)

        // IUsuarioRepository -> acesso appsettings.json
        public LoginController(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        [HttpPost]
        public IActionResult LoginUsuario(Login login)
        {
            // validar se o usuário existe.

            Usuario? usuario = _usuarioRepository.BuscarPorEmaileSenha(login.Email, login.Senha);

            // se existir, vamos criar as regras do TOKEN.

            // claims
            var claims = new List<Claim>
            {
                new Claim("id", usuario.IdUsuario.ToString()), // gerado pelo NEWID()
                new Claim("tipo", usuario.Perfil)
            };

            // vamos assinar com a chave secreta.

            var chave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Chave"]));

            // criar o crachá - regras, validade e assinatura.

            // retornar o TOKEN para o usuário.


            return Ok(login);
        }

        private void BuscarPorEmaileSenha(string email, string senha)
        {
            throw new NotImplementedException();
        }
    }
}
