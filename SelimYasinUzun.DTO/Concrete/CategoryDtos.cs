using SelimYasinUzun.DTO.Abstract;

namespace SelimYasinUzun.DTO.Concrete
{
    public class CategoryListDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProjectCount { get; set; }
    }

    public class CategoryCreateDto : IDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class CategoryUpdateDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
