using System.Data.Entity;
using System.Linq.Expressions;
using SelimYasinUzun.Core.Abstract;

namespace SelimYasinUzun.DataProvider.Concrete
{
    // [KATMAN: DataProvider - Generic Repository Somut Sınıfı]
    // Core katmanındaki IRepository<T> arayüzünü Entity Framework 6 ile uygular.
    // Servisler bu sınıfı doğrudan yapıcı metot (constructor) ile alır; Factory deseni kullanılmaz.
    public class EfRepository<T> : IRepository<T> where T : class
    {
        private readonly SelimYasinUzunDbContext _context;

        // Constructor Injection: Hangi DbContext üzerinden çalışacağını yapıcı metottan alır.
        public EfRepository(SelimYasinUzunDbContext context)
        {
            _context = context;
        }

        // READ (Listeleme): Tablodaki tüm kayıtları döner.
        // includes parametresi verilirse Eager Loading (SQL INNER/LEFT JOIN) ile ilişkili tablolar da çekilir.
        public List<T> GetAll(params Expression<Func<T, object>>[] includes)
        {
            // _context.Set<T>(): T hangi Entity ise (ör. Project) onun tablosunu (DbSet<Project>) dinamik olarak seçer.
            IQueryable<T> query = _context.Set<T>();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            // ToList() çağrıldığı anda SQL sorgusu veritabanında çalıştırılır ve sonuç belleğe alınır.
            return query.ToList();
        }

        // READ (Tek Kayıt): Primary Key (Id) değerine göre ilgili satırı hızlıca bulur (SELECT ... WHERE Id = @id).
        public T? GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        // CREATE (Ekleme): Yeni nesneyi EF takip listesine ekler ve SaveChanges() ile SQL INSERT çalıştırır.
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        // UPDATE (Güncelleme): Nesnenin durumunu Modified (Değiştirildi) olarak işaretler ve SQL UPDATE çalıştırır.
        public void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            _context.SaveChanges();
        }

        // DELETE (Silme): Nesneyi silinecek olarak işaretler ve SaveChanges() ile SQL DELETE çalıştırır.
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
        }

        // DbContext'in ömrü sayfa (istek) tarafından BasePage.OnUnload içinde yönetilir;
        // burada sadece IDisposable arayüz sözleşmesi karşılanır.
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
