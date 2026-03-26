using ConnectPlus.BdContext;
using ConnectPlus.Interfaces;
using ConnectPlus.Models;

namespace ConnectPlus.Repositories
{
    public class TipoContatoRepository : ITipoContatoRepository
    {
        private readonly EventContext _context;

        public TipoContatoRepository(EventContext context)
        {
            _context = context;
        }

        public List<TipoContato> Listar()
        {
            return _context.TiposContato.ToList();
        }

        public TipoContato BuscarPorId(int id)
        {
            return _context.TiposContato.FirstOrDefault(t => t.Id == id);
        }

        public void Cadastrar(TipoContato tipo)
        {
            _context.TiposContato.Add(tipo);
            _context.SaveChanges();
        }

        public void Atualizar(int id, TipoContato tipo)
        {
            var t = BuscarPorId(id);
            if (t != null)
            {
                t.Titulo = tipo.Titulo;
                _context.TiposContato.Update(t);
                _context.SaveChanges();
            }
        }

        public void Deletar(int id)
        {
            var t = BuscarPorId(id);
            if (t != null)
            {
                _context.TiposContato.Remove(t);
                _context.SaveChanges();
            }
        }
    }
}