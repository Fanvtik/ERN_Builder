using AutoMapper;
using ERN_Builder.Data;
using ERN_Builder.Model.Graph;
using ERN_Builder.Model.Sign;
using Microsoft.EntityFrameworkCore;

namespace ERN_Builder.Service.Graph
{
	public class GraphService
	{
		private readonly DBContext _context;
		readonly IMapper _mapper;
		public GraphService(DBContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<List<Model.Graph.Graph>> GetAllAsync()
		{
			return await _context.Graphes.AsNoTracking().ToListAsync();
		}
		public async Task<Model.Graph.Graph?> GetByIdAsync(int id)
		{
			return await _context.Graphes.Include("Nodes").Include("Edges").FirstOrDefaultAsync(x => x.Id == id);
		}
		public async Task AddAsync(Model.Graph.Graph graph)
		{
			_context.Graphes.Add(graph);
			await _context.SaveChangesAsync();
		}
		public async Task UpdateAsync(Sign updatedSign)
		{
			var sign = await _context.Signs
		.FirstOrDefaultAsync(s => s.Id == updatedSign.Id);

			if (sign is null)
				throw new NullReferenceException(nameof(sign));

			_mapper.Map(updatedSign, sign);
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
            var existing = await _context.Graphes
                .Include("Nodes")
                .Include("Edges")
                .FirstOrDefaultAsync(g => g.Id == updatedGraph.Id);

            if (existing is null)
                throw new NullReferenceException(nameof(existing));

            existing.Name = updatedGraph.Name;

            // Оновлюємо вузли та ребра
            existing.Nodes.Clear();
            foreach (var node in updatedGraph.Nodes)
                existing.Nodes.Add(node);

            existing.Edges.Clear();
            foreach (var edge in updatedGraph.Edges)
                existing.Edges.Add(edge);

            await _context.SaveChangesAsync();
        }
    }
}