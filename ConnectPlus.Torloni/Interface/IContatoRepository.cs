using ConnectPlus.Models;

namespace ConnectPlus.Interfaces
{
    public interface IContatoRepository
    {
        List<Contato> Listar();
        Contato BuscarPorId(int id);
        void Cadastrar(Contato contato);
        void Atualizar(int id, Contato contato);
        void Deletar(int id);
    }
}