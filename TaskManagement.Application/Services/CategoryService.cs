using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var cats = await _uow.Categories.GetCategoriesWithTaskCountAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(cats);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var cat = await _uow.Categories.GetByIdAsync(id);
            if (cat == null || cat.IsDeleted)
                throw new NotFoundException("Category", id);
            return _mapper.Map<CategoryDto>(cat);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var cat = _mapper.Map<Category>(dto);
            await _uow.Categories.AddAsync(cat);
            await _uow.SaveChangesAsync();
            return _mapper.Map<CategoryDto>(cat);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var cat = await _uow.Categories.GetByIdAsync(id);
            if (cat == null || cat.IsDeleted)
                throw new NotFoundException("Category", id);

            cat.IsDeleted = true;
            _uow.Categories.Update(cat);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}