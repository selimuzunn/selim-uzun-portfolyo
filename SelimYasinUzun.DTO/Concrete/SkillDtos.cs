using SelimYasinUzun.DTO.Abstract;

namespace SelimYasinUzun.DTO.Concrete
{
    public class SkillListDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public string Category { get; set; } = string.Empty;
    }

    public class SkillCreateDto : IDto
    {
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public string Category { get; set; } = string.Empty;
    }

    public class SkillUpdateDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}
