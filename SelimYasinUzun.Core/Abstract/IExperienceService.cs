using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.Core.Abstract
{
    public interface IExperienceService
    {
        List<ExperienceListDto> GetAll();
        ExperienceUpdateDto? GetById(int id);
        void Add(ExperienceCreateDto dto);
        void Update(ExperienceUpdateDto dto);
        void Delete(int id);
    }
}
