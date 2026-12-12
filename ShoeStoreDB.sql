/*
  ShoeStoreDB — учебный скрипт для ООО «Обувь».
  Запустите целиком в SQL Server Management Studio.
  Товары ограничены строками Excel, для которых есть фото с номером 1–12.
  Для каждого товара поле PhotoPath оставлено как «путь к фото».
  Пароли сохранены как в учебном Excel-файле.
*/
IF DB_ID(N'ShoeStoreDB') IS NULL CREATE DATABASE ShoeStoreDB;
GO
USE ShoeStoreDB;
GO

CREATE TABLE dbo.StoreRoles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);
CREATE TABLE dbo.StoreUsers (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Login NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.StoreRoles(RoleId)
);
CREATE TABLE dbo.StoreProducts (
    Article NVARCHAR(20) NOT NULL PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Unit NVARCHAR(20) NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    Supplier NVARCHAR(100) NULL,
    Manufacturer NVARCHAR(100) NULL,
    Category NVARCHAR(100) NULL,
    DiscountPercent DECIMAL(5,2) NOT NULL DEFAULT 0 CHECK (DiscountPercent BETWEEN 0 AND 100),
    Description NVARCHAR(1000) NULL,
    PhotoPath NVARCHAR(500) NULL
);
CREATE TABLE dbo.StoreProductSizes (
    ProductSizeId INT IDENTITY(1,1) PRIMARY KEY,
    Article NVARCHAR(20) NOT NULL,
    Size NVARCHAR(10) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    CONSTRAINT FK_ProductSizes_Products FOREIGN KEY (Article) REFERENCES dbo.StoreProducts(Article),
    CONSTRAINT UQ_ProductSizes_Article_Size UNIQUE (Article, Size)
);
CREATE TABLE dbo.StorePickupPoints (
    PickupPointId INT IDENTITY(1,1) PRIMARY KEY,
    Address NVARCHAR(250) NOT NULL UNIQUE
);
CREATE TABLE dbo.StoreOrders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NULL,
    PickupPointId INT NOT NULL,
    UserId INT NOT NULL,
    PickupCode NVARCHAR(20) NULL,
    Status NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointId) REFERENCES dbo.StorePickupPoints(PickupPointId),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES dbo.StoreUsers(UserId)
);
CREATE TABLE dbo.StoreOrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    Article NVARCHAR(20) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice >= 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.StoreOrders(OrderId),
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (Article) REFERENCES dbo.StoreProducts(Article)
);
GO
INSERT INTO dbo.StoreRoles(Name) VALUES (N'Администратор'),(N'Менеджер'),(N'Авторизированный клиент'),(N'Клиент');
GO
INSERT INTO dbo.StoreUsers(FullName, Login, Password, RoleId) VALUES
(N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67', 1),
(N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG', 1),
(N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ', 1),
(N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp', 2),
(N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR', 2),
(N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv', 2),
(N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9', 3),
(N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos', 3),
(N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT', 3),
(N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr', 3);
GO
INSERT INTO dbo.StoreProducts(Article,Name,Unit,Price,Supplier,Manufacturer,Category,DiscountPercent,Description,PhotoPath) VALUES
(N'А112Т4',N'Ботинки',N'шт.',4990.00,N'Kari',N'Kari',N'Женская обувь',3.00,N'Женские Ботинки демисезонные kari',N'путь к фото'),
(N'F635R4',N'Ботинки',N'шт.',3244.00,N'Обувь для вас',N'Marco Tozzi',N'Женская обувь',2.00,N'Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый',N'путь к фото'),
(N'H782T5',N'Туфли',N'шт.',4499.00,N'Kari',N'Kari',N'Мужская обувь',4.00,N'Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный',N'путь к фото'),
(N'G783F5',N'Ботинки',N'шт.',5900.00,N'Kari',N'Рос',N'Мужская обувь',2.00,N'Мужские ботинки Рос-Обувь кожаные с натуральным мехом',N'путь к фото'),
(N'J384T6',N'Ботинки',N'шт.',3800.00,N'Обувь для вас',N'Rieker',N'Мужская обувь',2.00,N'B3430/14 Полуботинки мужские Rieker',N'путь к фото'),
(N'D572U8',N'Кроссовки',N'шт.',4100.00,N'Обувь для вас',N'Рос',N'Мужская обувь',3.00,N'129615-4 Кроссовки мужские',N'путь к фото'),
(N'F572H7',N'Туфли',N'шт.',2700.00,N'Kari',N'Marco Tozzi',N'Женская обувь',2.00,N'Туфли Marco Tozzi женские летние, размер 39, цвет черный',N'путь к фото'),
(N'D329H3',N'Полуботинки',N'шт.',1890.00,N'Обувь для вас',N'Alessio Nesca',N'Женская обувь',4.00,N'Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый',N'путь к фото'),
(N'B320R5',N'Туфли',N'шт.',4300.00,N'Kari',N'Rieker',N'Женская обувь',2.00,N'Туфли Rieker женские демисезонные, размер 41, цвет коричневый',N'путь к фото'),
(N'G432E4',N'Туфли',N'шт.',2800.00,N'Kari',N'Kari',N'Женская обувь',3.00,N'Туфли kari женские TR-YR-413017, размер 37, цвет: черный',N'путь к фото'),
(N'P764G4',N'Туфли',N'шт.',6800.00,N'Kari',N'CROSBY',N'Женская обувь',15.00,N'Туфли женские, ARGO, размер 38',N'путь к фото'),
(N'T324F5',N'Сапоги',N'шт.',4699.00,N'Kari',N'CROSBY',N'Женская обувь',2.00,N'Сапоги замша Цвет: синий',N'путь к фото');
GO
INSERT INTO dbo.StoreProductSizes(Article,Size,StockQuantity) VALUES
(N'А112Т4',N'37',2),
(N'А112Т4',N'38',4),
(N'F635R4',N'38',5),
(N'F635R4',N'39',8),
(N'H782T5',N'42',2),
(N'H782T5',N'43',3),
(N'G783F5',N'41',3),
(N'G783F5',N'42',5),
(N'J384T6',N'42',6),
(N'J384T6',N'43',10),
(N'D572U8',N'41',2),
(N'D572U8',N'44',4),
(N'F572H7',N'38',6),
(N'F572H7',N'39',8),
(N'D329H3',N'37',4),
(N'B320R5',N'40',2),
(N'B320R5',N'41',4),
(N'G432E4',N'37',10),
(N'G432E4',N'38',5),
(N'P764G4',N'38',10),
(N'P764G4',N'39',5),
(N'T324F5',N'38',5);
GO
INSERT INTO dbo.StorePickupPoints(Address) VALUES
(N'420151, г. Лесной, ул. Вишневая, 32'),
(N'125061, г. Лесной, ул. Подгорная, 8'),
(N'630370, г. Лесной, ул. Шоссейная, 24'),
(N'400562, г. Лесной, ул. Зеленая, 32'),
(N'614510, г. Лесной, ул. Маяковского, 47'),
(N'410542, г. Лесной, ул. Светлая, 46'),
(N'620839, г. Лесной, ул. Цветочная, 8'),
(N'443890, г. Лесной, ул. Коммунистическая, 1'),
(N'603379, г. Лесной, ул. Спортивная, 46'),
(N'603721, г. Лесной, ул. Гоголя, 41'),
(N'410172, г. Лесной, ул. Северная, 13'),
(N'614611, г. Лесной, ул. Молодежная, 50'),
(N'454311, г.Лесной, ул. Новая, 19'),
(N'660007, г.Лесной, ул. Октябрьская, 19'),
(N'603036, г. Лесной, ул. Садовая, 4'),
(N'394060, г.Лесной, ул. Фрунзе, 43'),
(N'410661, г. Лесной, ул. Школьная, 50'),
(N'625590, г. Лесной, ул. Коммунистическая, 20'),
(N'625683, г. Лесной, ул. 8 Марта'),
(N'450983, г.Лесной, ул. Комсомольская, 26'),
(N'394782, г. Лесной, ул. Чехова, 3'),
(N'603002, г. Лесной, ул. Дзержинского, 28'),
(N'450558, г. Лесной, ул. Набережная, 30'),
(N'344288, г. Лесной, ул. Чехова, 1'),
(N'614164, г.Лесной,  ул. Степная, 30'),
(N'394242, г. Лесной, ул. Коммунистическая, 43'),
(N'660540, г. Лесной, ул. Солнечная, 25'),
(N'125837, г. Лесной, ул. Шоссейная, 40'),
(N'125703, г. Лесной, ул. Партизанская, 49'),
(N'625283, г. Лесной, ул. Победы, 46'),
(N'614753, г. Лесной, ул. Полевая, 35'),
(N'426030, г. Лесной, ул. Маяковского, 44'),
(N'450375, г. Лесной ул. Клубная, 44'),
(N'625560, г. Лесной, ул. Некрасова, 12'),
(N'630201, г. Лесной, ул. Комсомольская, 17'),
(N'190949, г. Лесной, ул. Мичурина, 26');
GO
SET IDENTITY_INSERT dbo.StoreOrders ON;
INSERT INTO dbo.StoreOrders(OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,Status) VALUES (1,N'2025-02-27',N'2025-04-20',1,4,N'901',N'Завершен');
INSERT INTO dbo.StoreOrders(OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,Status) VALUES (2,N'2022-09-28',N'2025-04-21',11,1,N'902',N'Завершен');
INSERT INTO dbo.StoreOrders(OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,Status) VALUES (3,N'2025-03-21',N'2025-04-22',2,2,N'903',N'Завершен');
INSERT INTO dbo.StoreOrders(OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,Status) VALUES (4,N'2025-02-20',N'2025-04-23',11,3,N'904',N'Завершен');
INSERT INTO dbo.StoreOrders(OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,Status) VALUES (5,N'2025-03-17',N'2025-04-24',2,4,N'905',N'Завершен');
INSERT INTO dbo.StoreOrders(OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,Status) VALUES (6,N'2025-03-01',N'2025-04-25',15,1,N'906',N'Завершен');
INSERT INTO dbo.StoreOrders(OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,Status) VALUES (8,N'2025-03-31',N'2025-04-27',19,3,N'908',N'Новый');
INSERT INTO dbo.StoreOrders(OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,Status) VALUES (9,N'2025-04-02',N'2025-04-28',5,4,N'909',N'Новый');
SET IDENTITY_INSERT dbo.StoreOrders OFF;
GO
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (1,N'А112Т4',2,4990.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (1,N'F635R4',2,3244.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (2,N'H782T5',1,4499.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (2,N'G783F5',1,5900.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (3,N'J384T6',10,3800.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (3,N'D572U8',10,4100.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (4,N'F572H7',5,2700.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (4,N'D329H3',4,1890.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (5,N'А112Т4',2,4990.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (5,N'F635R4',2,3244.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (6,N'H782T5',1,4499.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (6,N'G783F5',1,5900.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (8,N'F572H7',5,2700.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (8,N'D329H3',4,1890.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (9,N'B320R5',5,4300.00);
INSERT INTO dbo.StoreOrderItems(OrderId,Article,Quantity,UnitPrice) VALUES (9,N'G432E4',1,2800.00);
GO
-- Примечание: строка с датой заказа «30.02.2025» из исходного Excel не загружена,
-- поскольку такой календарной даты не существует. Заказ, содержащий только товары без фото,
-- также не загружен, чтобы соблюсти условие «оставить только товары с фотографиями».
