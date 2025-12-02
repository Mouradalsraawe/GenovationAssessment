using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Application.Interfaces;
using Genovation.Assessment.Infrastructure.Entities;
using Genovation.Assessment.Infrastructure.Repositories;

namespace Genovation.Assessment.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _repo;
        public ProductService(IGenericRepository<Product> repo) => _repo = repo;

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var entity = new Product { Name = dto.Name, Description = dto.Description, Price = dto.Price };
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return new ProductDto(entity.Id, entity.Name, entity.Description, entity.Price, entity.CreatedAt);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetAsync(id);
            if (entity == null) return false;
            _repo.Remove(entity);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.CreatedAt));
        }

        public async Task<ProductDto?> GetAsync(Guid id)
        {
            var p = await _repo.GetAsync(id);
            return p == null ? null : new ProductDto(p.Id, p.Name, p.Description, p.Price, p.CreatedAt);
        }

        public async Task<bool> UpdateAsync(Guid id, Dtos.UpdateProductDto dto)
        {
            var p = await _repo.GetAsync(id);
            if (p == null) return false;
            p.Name = dto.Name;
            p.Description = dto.Description;
            p.Price = dto.Price;
            _repo.Update(p);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}
