-- Buraya öz bazanın adını yaz (məsələn: WebApplication5)
USE BookStoreDb;
GO
INSERT INTO Books (Title, Author, Category, Price, Stock, PageCount, PublishedYear, isAvailable)
VALUES 
('Səfillər', 'Viktor Hüqo', 'Romantizm', 15.50, 10, 500, 1862, 1),
('Cinayət və Cəza', 'Fyodor Dostoyevski', 'Psixoloji', 18.00, 7, 600, 1866, 1),
('1984', 'Corc Oruell', 'Distopiya', 12.00, 15, 328, 1949, 1),
('Kiçik Şahzadə', 'Antuan de Sent-Экзюпери', 'Nağıl', 8.50, 25, 96, 1943, 1),
('İçimizdəki Şeytan', 'Səlahəddin Əli', 'Roman', 10.00, 12, 250, 1940, 1),
('Kürk Mäntolu Madonna', 'Səlahəddin Əli', 'Roman', 9.50, 20, 160, 1943, 1),
('Saatları Tənzimləmə İnstitutu', 'Əhməd Hamdi Tanpınar', 'Klassika', 16.00, 8, 390, 1961, 1),
('Alхіmik', 'Paulo Koelyo', 'Fəlsəfi', 11.00, 30, 180, 1988, 1),
('Şeker Portakalı', 'Jose Mauro de Vasconcelos', 'Roman', 9.00, 18, 200, 1968, 1),
('Bəyaz Gəmi', 'Çingiz Aytmatov', 'Povest', 10.50, 14, 170, 1970, 1),
('Gün Var Asra Bərabər', 'Çingiz Aytmatov', 'Roman', 14.00, 9, 412, 1980, 1),
('Mələklər və İblislər', 'Den Braun', 'Detektiv', 17.50, 11, 550, 2000, 1),
('Da Vinçi Şifrəsi', 'Den Braun', 'Detektiv', 18.50, 13, 480, 2003, 1),
('Martin İden', 'Cek London', 'Roman', 13.50, 16, 400, 1909, 1),
('Qürur və Qərəz', 'Ceyn Ostin', 'Klassika', 12.50, 22, 432, 1813, 1);;
