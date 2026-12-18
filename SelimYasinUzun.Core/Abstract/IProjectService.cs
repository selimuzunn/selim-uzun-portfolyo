using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.Core.Abstract
{
    public interface IProjectService
    {
        List<ProjectListDto> GetAll();
        List<ProjectListDto> GetByCategory(int categoryId);
        ProjectListDto? GetDetailById(int id);
        ProjectUpdateDto? GetById(int id);
        void Add(ProjectCreateDto dto);
        void Update(ProjectUpdateDto dto);
        void Delete(int id);
    }
}
