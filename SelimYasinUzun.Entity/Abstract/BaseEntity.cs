namespace SelimYasinUzun.Entity.Abstract
{
    // [KATMAN: Entity - Soyut Temel Sınıf]
    // abstract olarak tanımlanmıştır; tek başına 'new BaseEntity()' ile nesne üretilemez.
    // Tüm veritabanı tablolarındaki ortak Birincil Anahtar (Primary Key - Id) özelliğini
    // kalıtım (Inheritance) yoluyla alt sınıflara aktararak kod tekrarını önler.
    public abstract class BaseEntity
    {
        // Entity Framework, "Id" isimli özelliği otomatik olarak Primary Key ve Identity (otomatik artan) yapar.
        public int Id { get; set; }
    }
}
