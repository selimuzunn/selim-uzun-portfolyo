using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.Core.Abstract
{
    public interface ICategoryService
    {
        List<CategoryListDto> GetAll();
        CategoryUpdateDto? GetById(int id);
        void Add(CategoryCreateDto dto);
        void Update(CategoryUpdateDto dto);
        bool Delete(int id);
    }
}
