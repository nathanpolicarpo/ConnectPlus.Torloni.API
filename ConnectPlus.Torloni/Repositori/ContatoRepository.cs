using ConnectPlus.BdContext;
using ConnectPlus.Interfaces;
using ConnectPlus.Models;

namespace ConnectPlus.Repositories
{
    public class ContatoRepository : IContatoRepository
    {
        private readonly EventContext _context;

        public ContatoRepository(EventContext context)
        {
            _context = context;
        }

        public List<Contato> Listar()
        {
            return _context.Contato.ToList();
        }

        public Contato BuscarPorId(int id)
        {
            return _context.Contato.FirstOrDefault(c => c.Id == id);
        }

        public void Cadastrar(Contato contato)
        {
            _context.Contato.Add(contato);
            _context.SaveChanges();
        }

        public void Atualizar(int id, Contato contato)
        {
            var c = BuscarPorId(id);
            if (c != null)
            {
                c.Nome = contato.Nome;
                c.FormaContato = contato.FormaContato;
                c.TipoContatoId = contato.TipoContatoId;

                _context.Contato.Update(c);
                _context.SaveChanges();
            }
        }

        public void Deletar(int id)
        {
            var c = BuscarPorId(id);
            if (c != null)
            {
                _context.Contato.Remove(c);
                _context.SaveChanges();
            }
        }
    }
}