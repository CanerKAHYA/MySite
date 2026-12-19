using MySite.DTO.Abstract;

namespace MySite.DTO.Concrete.Category
{
    public class CategoryListDto : IDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProjectCount { get; set; }
    }

    // Id yok: Id'yi veritabanı verir.
    public class CategoryCreateDto : IDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class CategoryUpdateDto : CategoryCreateDto, IUpdateDto
    {
        public int Id { get; set; }
    }
}
