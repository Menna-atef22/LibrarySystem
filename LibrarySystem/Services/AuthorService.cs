using AutoMapper;
using LibrarySystem.Dtos.AuthorDtos;
using LibrarySystem.Entities;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class AuthorService(IAuthorRepository authorRepository, IGenericRepository<Author> repository, IMapper mapper) : IAuthorService
    {
        public async Task<GenericResult<PaginatedList<GetAuthorResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var authors = await authorRepository.GetAllAsync(pageNumber, pageSize, searchTerm);

            var response = new PaginatedList<GetAuthorResponse>
            {
                PageNumber = authors.PageNumber,
                PageSize = authors.PageSize,
                TotalPages = authors.TotalPages,
                TotalRecords = authors.TotalRecords,
                Data = mapper.Map<IEnumerable<GetAuthorResponse>>(authors.Data ?? Enumerable.Empty<Author>())
            };

            return GenericResult<PaginatedList<GetAuthorResponse>>.Success(response);
        }

        public async Task<GenericResult<GetAuthorResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<GetAuthorResponse>.Failure($"Author with Id = {id} is not found.");

            var response = mapper.Map<GetAuthorResponse>(entity);

            return GenericResult<GetAuthorResponse>.Success(response);
        }

        public async Task<GenericResult<GetAuthorResponse>> CreateAsync(CreateAuthorRequest request)
        {
            var entity = mapper.Map<Author>(request);

            var model = await repository.CreateAsync(entity);

            return GenericResult<GetAuthorResponse>.Success(mapper.Map<GetAuthorResponse>(model));
        }

        public async Task<GenericResult<bool>> UpdateAsync(UpdateAuthorRequest request)
        {
            var entity = await repository.GetByIdAsync(request.Id);

            if (entity is null)
                return GenericResult<bool>.Failure($"Author with Id = {request.Id} is not found.");

            // Copy only the DTO fields onto the tracked entity (audit columns are left untouched)
            mapper.Map(request, entity);

            await repository.UpdateAsync(entity);

            return GenericResult<bool>.Success(true);
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure($"Author with Id = {id} is not found.");
        }
    }
}
