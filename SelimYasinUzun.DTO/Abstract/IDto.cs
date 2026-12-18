namespace SelimYasinUzun.DTO.Abstract
{
    // [KATMAN: DTO (Data Transfer Object) - İşaretleyici Arayüz (Marker Interface)]
    // Neden Entity yerine DTO kullanıyoruz?
    // 1. Güvenlik: Veritabanı tablolarını (Entity) doğrudan arayüze (UI) açmayız (ör. PasswordHash gizlenir).
    // 2. Bağımsızlık: UI katmanı veritabanı yapısına bağımlı kalmaz; sadece ekranda gereken alanlar taşınır.
    // 3. Esneklik: Listeleme (ListDto), Ekleme (CreateDto) ve Güncelleme (UpdateDto) için farklı alanlar tanımlanabilir.
    public interface IDto
    {
    }
}
