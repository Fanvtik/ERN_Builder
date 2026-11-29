using AutoMapper;
using ERN_Builder.Data;
using ERN_Builder.Interface.Repository;
using Microsoft.EntityFrameworkCore;

namespace ERN_Builder.Repository.Graph
{
    public class GraphRepository : IGraphRepository
    {
        private readonly DBContext _context;
        private readonly IMapper _mapper;

        public GraphRepository(DBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<Model.Graph.Graph>> GetAllAsync()
        {
            return await _context.Graphes
                .AsNoTracking()
                .Include(g => g.Nodes)
                .ToListAsync();
        }

        public async Task<Model.Graph.Graph?> GetByIdAsync(int id)
        {
            return await _context.Graphes
                .AsNoTracking()
                .Include("Nodes")
                .Include("Edges")
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Model.Graph.Graph graph)
        {
            _context.Graphes.Add(graph);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var graph = await _context.Graphes.FindAsync(id);

            if (graph is null)
                throw new NullReferenceException(nameof(graph));

            _context.Graphes.Remove(graph);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Model.Graph.Graph updatedGraph)
        {
            _context.ChangeTracker.Clear();

            var existing = await _context.Graphes
                .Include("Nodes")
                .Include("Edges")
                .FirstOrDefaultAsync(g => g.Id == updatedGraph.Id);

            if (existing is null)
                throw new NullReferenceException(nameof(existing));

            existing.Name = updatedGraph.Name;

            // 1. Повністю видаляємо старі вузли та ребра з БД
            _context.RemoveRange(existing.Nodes);
            _context.RemoveRange(existing.Edges);
            await _context.SaveChangesAsync();

            // 2. Додаємо актуальні вузли та ребра як нові записи (Id = 0)
            foreach (var node in updatedGraph.Nodes)
            {
                node.Id = 0;
                node.GraphId = existing.Id;
                existing.Nodes.Add(node);
            }

            foreach (var edge in updatedGraph.Edges)
            {
                edge.Id = 0;
                edge.GraphId = existing.Id;
                existing.Edges.Add(edge);
            }

            await _context.SaveChangesAsync();
        }
    }
}