using ConnectPlus.Models;

namespace ConnectPlus.Interfaces
{
    public interface ITipoContatoRepository
    {
        List<TipoContato> Listar();
        TipoContato BuscarPorId(int id);
        void Cadastrar(TipoContato tipo);
        void Atualizar(int id, TipoContato tipo);
        void Deletar(int id);
    }
}