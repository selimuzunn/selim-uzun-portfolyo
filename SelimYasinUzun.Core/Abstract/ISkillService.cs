using SelimYasinUzun.DTO.Concrete;

namespace SelimYasinUzun.Core.Abstract
{
    public interface ISkillService
    {
        List<SkillListDto> GetAll();
        SkillUpdateDto? GetById(int id);
        void Add(SkillCreateDto dto);
        void Update(SkillUpdateDto dto);
        void Delete(int id);
    }
}
