use TestDb;

CREATE TABLE Urunler (
    UrunID INT IDENTITY(1,1) PRIMARY KEY,
    UrunAdi NVARCHAR(100) NOT NULL,
    Kategori NVARCHAR(50),
    Fiyat DECIMAL(10,2) NOT NULL,
    StokMiktari INT NOT NULL
);


CREATE TABLE Musteriler (
    MusteriID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100),
    Telefon NVARCHAR(20)
);

CREATE TABLE Siparisler (
    SiparisID INT IDENTITY(1,1) PRIMARY KEY,
    MusteriID INT NOT NULL,
    SiparisTarihi DATETIME NOT NULL DEFAULT GETDATE(),
    ToplamTutar DECIMAL(12,2),
    FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID)
);


CREATE TABLE SiparisDetaylari (
    SiparisDetayID INT IDENTITY(1,1) PRIMARY KEY,
    SiparisID INT NOT NULL,
    UrunID INT NOT NULL,
    Adet INT NOT NULL,
    BirimFiyat DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (SiparisID) REFERENCES Siparisler(SiparisID),
    FOREIGN KEY (UrunID) REFERENCES Urunler(UrunID)
);


-- Ürünler
INSERT INTO Urunler (UrunAdi, Kategori, Fiyat, StokMiktari)
VALUES 
('Laptop', 'Elektronik', 25000, 10),
('Telefon', 'Elektronik', 15000, 25),
('Kulaklýk', 'Aksesuar', 1200, 50),
('Kahve Makinesi', 'Ev Aletleri', 3500, 15);

-- Müþteriler
INSERT INTO Musteriler (Ad, Soyad, Email, Telefon)
VALUES
('Ahmet', 'Yýlmaz', 'ahmet@example.com', '05554443322'),
('Ayþe', 'Demir', 'ayse@example.com', '05553334455');

-- Sipariþler
INSERT INTO Siparisler (MusteriID, ToplamTutar) VALUES (1, 26500);
INSERT INTO Siparisler (MusteriID, ToplamTutar) VALUES (2, 15000);

-- Sipariþ Detaylarý
INSERT INTO SiparisDetaylari (SiparisID, UrunID, Adet, BirimFiyat)
VALUES
(1, 1, 1, 25000), -- Ahmet: 1 Laptop
(1, 3, 1, 1500),  -- Ahmet: 1 Kulaklýk
(2, 2, 1, 15000); -- Ayþe: 1 Telefon


select *from Musteriler
select*from Urunler
select*from Siparisler
select *from SiparisDetaylari





