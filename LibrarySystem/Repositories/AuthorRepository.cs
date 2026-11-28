using Microsoft.EntityFrameworkCore;
using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Results;

namespace LibrarySystem.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public AuthorRepository(ApplicationDbContext dbContext)
            => _dbContext = dbContext;

        public async Task<IEnumerable<Author>> GetAllAsync()
            => await _dbContext.Authors.AsNoTracking().ToListAsync();

        public async Task<PaginatedList<Author>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var paginatedList = new PaginatedList<Author>
            {
                PageNumber = pageNumber < 1 ? 1 : pageNumber,
                PageSize = pageSize < 1 ? 10 : pageSize // PaginatedList clamps it to the max page size
            };

            IQueryable<Author> query = _dbContext.Authors.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(a => a.Name.Contains(searchTerm));

            var totalCount = await query.CountAsync();

            paginatedList.Data = await query.OrderBy(a => a.Id)
                                            .Skip((paginatedList.PageNumber - 1) * paginatedList.PageSize)
                                            .Take(paginatedList.PageSize)
                                            .ToListAsync();

            paginatedList.TotalRecords = totalCount;
            paginatedList.TotalPages = (int)Math.Ceiling(totalCount / (double)paginatedList.PageSize);

            return paginatedList;
        }

        public async Task<Author?> GetByIdAsync(int id)
            => await _dbContext.Authors.FindAsync(id);

        public async Task<Author> CreateAsync(Author author)
        {
            await _dbContext.Authors.AddAsync(author);
            await _dbContext.SaveChangesAsync();
            return author;
        }

        public async Task<bool> UpdateAsync(Author author)
        {
            var existing = await GetByIdAsync(author.Id);

            if (existing is null)
                return false;

            if (!ReferenceEquals(existing, author))
                _dbContext.Entry(existing).CurrentValues.SetValues(author);

            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);

            if (entity is null)
                return false;

            _dbContext.Authors.Remove(entity);
            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}
