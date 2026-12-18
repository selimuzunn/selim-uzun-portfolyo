using System.Linq.Expressions;

namespace SelimYasinUzun.Core.Abstract
{
    // [KATMAN: Core - Generic Repository Tasarım Deseni Arayüzü]
    // Neden Generic (<T>)?: Her tablo için ayrı ayrı Ekle/Sil/Güncelle/Listele yazmak yerine
    // tek bir arayüzle tüm Entity sınıflarına (Project, Category, Skill vb.) hizmet verir.
    // "where T : class" kısıtı: T'nin sadece referans tipi (sınıf/Entity) olmasını zorunlu kılar.
    // Soyutlama (Abstraction): Core katmanı veritabanının EF6 mı, ADO.NET mi, Dapper mı olduğunu bilmez;
    // sadece bu sözleşmeyi bilir (Gevşek Bağlılık / Loose Coupling).
    public interface IRepository<T> : IDisposable where T : class
    {
        // Tüm kayıtları getirir. "params Expression..." ile ilişkili tablolar (JOIN / Include) opsiyonel olarak eklenebilir.
        List<T> GetAll(params Expression<Func<T, object>>[] includes);

        // Birincil anahtara (Id) göre tek bir kayıt getirir; bulamazsa null döner.
        T? GetById(int id);

        // Yeni kayıt ekler (INSERT).
        void Add(T entity);

        // Mevcut kaydı günceller (UPDATE).
        void Update(T entity);

        // Kaydı siler (DELETE).
        void Delete(T entity);
    }
}
