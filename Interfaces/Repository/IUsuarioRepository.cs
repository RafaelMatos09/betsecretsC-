using betsecrets.Modelos;

namespace betsecrets.Interfaces.Repository
{
    public interface IUsuarioRepository
    {
        Task<List<UsuarioModel>> ListarUsuarios();
        Task<UsuarioModel?> BuscarPorEmail(string email);
        Task<UsuarioModel?> CadastrarUsuario(UsuarioModel usuario);
        Task CadastraRegistroAcesso(long usuarioId, string? ip, string? sistemaOperacional);
    }
}
