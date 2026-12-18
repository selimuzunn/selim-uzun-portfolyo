using SelimYasinUzun.DTO.Abstract;

namespace SelimYasinUzun.DTO.Concrete
{
    public class AboutDto : IDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string GithubUrl { get; set; } = string.Empty;
        public string LinkedInUrl { get; set; } = string.Empty;
    }

    public class AboutUpdateDto : IDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string GithubUrl { get; set; } = string.Empty;
        public string LinkedInUrl { get; set; } = string.Empty;
    }
}
