-- =============================================================
-- Selim Yasin Uzun Portfolyo Sitesi - MSSQL Veritabanı Sorguları
-- Veritabanı Adı: SelimYasinUzunPortfolioDb
-- =============================================================

-- 1. Veritabanını seç
USE SelimYasinUzunPortfolioDb;
GO

-- 2. Tüm tabloları ve kayıt sayılarını kontrol et
SELECT 'Abouts' AS Tablo, COUNT(*) AS KayitSayisi FROM Abouts
UNION ALL
SELECT 'Categories', COUNT(*) FROM Categories
UNION ALL
SELECT 'Projects', COUNT(*) FROM Projects
UNION ALL
SELECT 'Skills', COUNT(*) FROM Skills
UNION ALL
SELECT 'Experiences', COUNT(*) FROM Experiences
UNION ALL
SELECT 'Messages', COUNT(*) FROM Messages
UNION ALL
SELECT 'AdminUsers', COUNT(*) FROM AdminUsers;
GO

-- 3. Hakkımda bilgisini getir
SELECT Id, FullName, Title, Email, Location FROM Abouts;
GO

-- 4. Projeleri kategorileriyle birlikte listele (INNER JOIN - Foreign Key ilişkisi)
SELECT 
    p.Id,
    p.Title AS ProjeAdi,
    c.Name AS Kategori,
    p.Technologies AS Teknolojiler,
    p.GithubUrl
FROM Projects p
INNER JOIN Categories c ON p.CategoryId = c.Id
ORDER BY p.Id DESC;
GO

-- 5. Kategorilere göre proje sayıları (GROUP BY)
SELECT 
    c.Name AS KategoriAdi,
    COUNT(p.Id) AS ProjeSayisi
FROM Categories c
LEFT JOIN Projects p ON p.CategoryId = c.Id
GROUP BY c.Name
ORDER BY ProjeSayisi DESC;
GO

-- 6. Yetenekleri seviyesine göre sırala
SELECT Id, Name AS Yetenek, Category AS Grup, Level AS Seviye
FROM Skills
ORDER BY Level DESC;
GO

-- 7. Deneyim ve eğitim geçmişini listele
SELECT Id, Company AS Kurum, Position AS Pozisyon, StartDate, EndDate,
       CASE WHEN IsEducation = 1 THEN 'Eğitim' ELSE 'Deneyim' END AS Tur
FROM Experiences
ORDER BY Id DESC;
GO

-- 8. Okunmamış iletişim mesajlarını getir
SELECT Id, Name, Email, Subject, CreatedDate, IsRead
FROM Messages
WHERE IsRead = 0
ORDER BY CreatedDate DESC;
GO

-- 9. Örnek INSERT / UPDATE / DELETE sorguları (Test amaçlı)
-- INSERT INTO Categories (Name) VALUES (N'Yapay Zeka');
-- UPDATE Skills SET Level = 92 WHERE Name LIKE N'%C#%';
-- UPDATE Messages SET IsRead = 1 WHERE Id = 1;
-- DELETE FROM Categories WHERE Name = N'Yapay Zeka';
GO
