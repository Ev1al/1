CREATE TABLE Типы_материалов (
    id_типа INT IDENTITY(1,1) PRIMARY KEY,
    название NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE Материалы (
    id_материала INT IDENTITY(1,1) PRIMARY KEY,
    id_типа INT NOT NULL,
    наименование NVARCHAR(200) NOT NULL,
    единица_измерения NVARCHAR(20) NOT NULL,
    количество_в_упаковке INT NOT NULL CHECK (количество_в_упаковке > 0),
    минимальное_количество INT NOT NULL DEFAULT 0 CHECK (минимальное_количество >= 0),
    цена_за_единицу DECIMAL(10,2) NOT NULL CHECK (цена_за_единицу >= 0),
    описание NVARCHAR(500),
    путь_к_изображению NVARCHAR(255),
    FOREIGN KEY (id_типа) REFERENCES Типы_материалов(id_типа) ON DELETE CASCADE
);
GO

CREATE TABLE Поставщики (
    id_поставщика INT IDENTITY(1,1) PRIMARY KEY,
    наименование_компании NVARCHAR(200) NOT NULL,
    тип_поставщика NVARCHAR(50),
    инн NVARCHAR(12) UNIQUE,
    телефон_контактный NVARCHAR(20),
    email_контактный NVARCHAR(100),
    рейтинг DECIMAL(3,2) DEFAULT 0.00 CHECK (рейтинг >= 0.00 AND рейтинг <= 5.00),
    дата_начала_сотрудничества DATE DEFAULT GETDATE(),
    активен BIT DEFAULT 1
);
GO

CREATE TABLE Поставки (
    id_поставки INT IDENTITY(1,1) PRIMARY KEY,
    id_поставщика INT NOT NULL,
    id_материала INT NOT NULL,
    количество INT NOT NULL CHECK (количество > 0),
    цена_за_единицу DECIMAL(10,2) NOT NULL CHECK (цена_за_единицу >= 0),
    дата_поставки DATE DEFAULT GETDATE(),
    FOREIGN KEY (id_поставщика) REFERENCES Поставщики(id_поставщика) ON DELETE CASCADE,
    FOREIGN KEY (id_материала) REFERENCES Материалы(id_материала) ON DELETE CASCADE
);
GO

CREATE TABLE История_изменений_склада (
    id_записи INT IDENTITY(1,1) PRIMARY KEY,
    id_материала INT NOT NULL,
    изменение_количества INT NOT NULL,
    тип_операции NVARCHAR(20) NOT NULL,
    дата_операции DATETIME DEFAULT GETDATE(),
    ссылка_на_документ NVARCHAR(100),
    остаток_после_операции INT NOT NULL DEFAULT 0 CHECK (остаток_после_операции >= 0),
    FOREIGN KEY (id_материала) REFERENCES Материалы(id_материала) ON DELETE CASCADE
);
GO

CREATE TABLE Должности (
    id_должности INT IDENTITY(1,1) PRIMARY KEY,
    название NVARCHAR(100) NOT NULL UNIQUE,
    оклад DECIMAL(10,2) CHECK (оклад >= 0)
);
GO

CREATE TABLE Сотрудники (
    id_сотрудника INT IDENTITY(1,1) PRIMARY KEY,
    фио NVARCHAR(150) NOT NULL,
    дата_рождения DATE,
    паспортные_данные NVARCHAR(100),
    банковские_реквизиты NVARCHAR(50),
    наличие_семьи BIT DEFAULT 0,
    состояние_здоровья NVARCHAR(200),
    id_должности INT NOT NULL,
    карта_доступа NVARCHAR(50) UNIQUE,
    FOREIGN KEY (id_должности) REFERENCES Должности(id_должности) ON DELETE CASCADE
);
GO

CREATE TABLE Типы_продукции (
    id_типа_продукции INT IDENTITY(1,1) PRIMARY KEY,
    название NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE Продукция (
    id_продукции INT IDENTITY(1,1) PRIMARY KEY,
    id_типа_продукции INT NOT NULL,
    артикул NVARCHAR(50) NOT NULL UNIQUE,
    наименование NVARCHAR(200) NOT NULL,
    описание NVARCHAR(500),
    путь_к_изображению NVARCHAR(255),
    минимальная_стоимость_для_партнера DECIMAL(10,2) NOT NULL CHECK (минимальная_стоимость_для_партнера >= 0),
    длина_упаковки DECIMAL(5,2) CHECK (длина_упаковки > 0),
    ширина_упаковки DECIMAL(5,2) CHECK (ширина_упаковки > 0),
    высота_упаковки DECIMAL(5,2) CHECK (высота_упаковки > 0),
    вес_без_упаковки DECIMAL(6,3) CHECK (вес_без_упаковки > 0),
    вес_с_упаковкой DECIMAL(6,3) CHECK (вес_с_упаковкой > 0),
    сертификат_качества NVARCHAR(255),
    номер_стандарта NVARCHAR(50),
    время_изготовления INT CHECK (время_изготовления > 0),
    себестоимость DECIMAL(10,2) CHECK (себестоимость >= 0),
    номер_цеха INT,
    количество_человек INT CHECK (количество_человек > 0),
    FOREIGN KEY (id_типа_продукции) REFERENCES Типы_продукции(id_типа_продукции)
);
GO

CREATE TABLE Партнеры (
    id_партнера INT IDENTITY(1,1) PRIMARY KEY,
    тип NVARCHAR(50),
    наименование_компании NVARCHAR(200) NOT NULL,
    юридический_адрес NVARCHAR(300),
    инн NVARCHAR(12) UNIQUE,
    фио_директора NVARCHAR(150),
    телефон NVARCHAR(20),
    email NVARCHAR(100),
    логотип NVARCHAR(255),
    рейтинг DECIMAL(3,2) DEFAULT 0.00 CHECK (рейтинг >= 0.00 AND рейтинг <= 5.00),
    места_продаж NVARCHAR(500),
    история_реализации DECIMAL(12,2) DEFAULT 0.00
);
GO

CREATE TABLE Заявки (
    id_заявки INT IDENTITY(1,1) PRIMARY KEY,
    id_партнера INT NOT NULL,
    id_сотрудника INT NOT NULL,
    дата_создания DATETIME DEFAULT GETDATE(),
    статус NVARCHAR(30) NOT NULL DEFAULT 'Создана'
        CHECK (статус IN ('Создана', 'Ожидает оплаты', 'Оплачена', 'В производстве', 'Готова', 'Выполнена', 'Отменена')),
    сумма_заказа DECIMAL(15,2) DEFAULT 0.00,
    дата_оплаты DATETIME NULL,
    способ_доставки NVARCHAR(50) DEFAULT 'Самовывоз',
    FOREIGN KEY (id_партнера) REFERENCES Партнеры(id_партнера) ON DELETE CASCADE,
    FOREIGN KEY (id_сотрудника) REFERENCES Сотрудники(id_сотрудника) ON DELETE CASCADE
);
GO

CREATE TABLE Позиции_заявки (
    id_заявки INT,
    id_продукции INT,
    количество INT NOT NULL CHECK (количество > 0),
    цена_за_единицу DECIMAL(10,2) NOT NULL CHECK (цена_за_единицу >= 0),
    PRIMARY KEY (id_заявки, id_продукции),
    FOREIGN KEY (id_заявки) REFERENCES Заявки(id_заявки) ON DELETE CASCADE,
    FOREIGN KEY (id_продукции) REFERENCES Продукция(id_продукции) ON DELETE CASCADE
);
GO

CREATE TABLE Материалы_для_продукции (
    id_продукции INT,
    id_материала INT,
    количество_на_единицу DECIMAL(10,3) NOT NULL CHECK (количество_на_единицу > 0),
    PRIMARY KEY (id_продукции, id_материала),
    FOREIGN KEY (id_продукции) REFERENCES Продукция(id_продукции) ON DELETE CASCADE,
    FOREIGN KEY (id_материала) REFERENCES Материалы(id_материала) ON DELETE CASCADE
);
GO

-- Типы материалов
INSERT INTO Типы_материалов (название) VALUES ('Глина'), ('Краситель'), ('Песок');

-- Материалы
INSERT INTO Материалы (id_типа, наименование, единица_измерения, количество_в_упаковке, минимальное_количество, цена_за_единицу, описание)
VALUES 
(1, 'Белая глина К-1', 'кг', 25, 100, 120.50, 'Высококачественная белая глина'),
(2, 'Краситель красный R-20', 'л', 10, 50, 350.00, 'Пищевой краситель для глазури'),
(3, 'Кварцевый песок', 'кг', 50, 200, 45.75, 'Чистый кварцевый песок');

-- Поставщики
INSERT INTO Поставщики (наименование_компании, тип_поставщика, инн, телефон_контактный, email_контактный, рейтинг, дата_начала_сотрудничества)
VALUES 
('ООО "Глиняные горизонты"', 'Сырье', '7712345678', '+7 (495) 123-45-67', 'info@glina.ru', 4.8, '2020-03-15'),
('АО "Цветной мир"', 'Красители', '7723456789', '+7 (495) 234-56-78', 'color@tsvet.ru', 4.5, '2019-07-22'),
('ООО "Песчаный берег"', 'Сырье', '7734567890', '+7 (495) 345-67-89', 'sand@pesok.ru', 4.2, '2021-01-10');

-- Поставки
INSERT INTO Поставки (id_поставщика, id_материала, количество, цена_за_единицу, дата_поставки)
VALUES 
(1, 1, 100, 120.50, '2025-01-10'),
(2, 2, 100, 350.00, '2025-01-12'),
(3, 3, 300, 45.75, '2025-01-11');

-- История изменений склада (с текущим остатком)
INSERT INTO История_изменений_склада (id_материала, изменение_количества, тип_операции, ссылка_на_документ, остаток_после_операции)
VALUES 
(1, 100, 'Приход', 'ПОСТАВКА-001', 100),
(1, -20, 'Расход', 'ПРОИЗВ-001', 80),
(2, 100, 'Приход', 'ПОСТАВКА-002', 100),
(3, 300, 'Приход', 'ПОСТАВКА-003', 300);

-- Должности
INSERT INTO Должности (название, оклад) VALUES 
('Мастер производства', 85000),
('Менеджер', 75000),
('Кладовщик', 60000);

-- Сотрудники
INSERT INTO Сотрудники (фио, дата_рождения, паспортные_данные, id_должности, карта_доступа)
VALUES 
('Иванов Иван Иванович', '1985-03-12', '45 12 567890', 1, 'CARD001'),
('Петрова Анна Сергеевна', '1990-07-22', '46 23 123456', 2, 'CARD002'),
('Сидоров Пётр Николаевич', '1988-11-05', '47 34 987654', 3, 'CARD003');

-- Типы продукции
INSERT INTO Типы_продукции (название) VALUES ('Настенная плитка'), ('Напольная плитка');

-- Продукция
INSERT INTO Продукция (id_типа_продукции, артикул, наименование, минимальная_стоимость_для_партнера, время_изготовления, себестоимость, номер_цеха, количество_человек)
VALUES 
(1, 'PLT-W001', 'Плитка настенная белая 30x60', 500.00, 8, 380.00, 1, 3),
(2, 'PLT-F001', 'Плитка напольная серая 60x60', 700.00, 10, 520.00, 2, 4);

-- Материалы для продукции
INSERT INTO Материалы_для_продукции (id_продукции, id_материала, количество_на_единицу)
VALUES 
(1, 1, 2.500), -- 2.5 кг глины на плитку
(1, 2, 0.150), -- 0.15 л красителя
(2, 1, 4.000), -- 4 кг глины на напольную плитку
(2, 3, 1.200); -- 1.2 кг песка

-- Партнеры
INSERT INTO Партнеры (наименование_компании, инн, телефон, email, рейтинг, история_реализации)
VALUES 
('ООО "СтройМаркет"', '7734567890', '+7 (495) 555-66-77', 'info@stroi.ru', 4.6, 1250000.00),
('ИП Смирнов А.В.', '7745678901', '+7 (495) 666-77-88', 'smirnov@ip.ru', 4.3, 800000.00);

-- Заявки
INSERT INTO Заявки (id_партнера, id_сотрудника, статус, сумма_заказа)
VALUES 
(1, 2, 'Создана', 15000.00),
(2, 2, 'Оплачена', 21000.00);

-- Позиции заявок
INSERT INTO Позиции_заявки (id_заявки, id_продукции, количество, цена_за_единицу)
VALUES 
(1, 1, 30, 500.00),
(2, 2, 30, 700.00);

CREATE TABLE Пользователи (
    id_пользователя INT IDENTITY(1,1) PRIMARY KEY,
    логин NVARCHAR(100) NOT NULL UNIQUE,
	пароль NVARCHAR(100) NOT NULL 
);
GO


INSERT INTO Пользователи(логин, пароль)
VALUES ('admin', 'admin'), 
('manager', 'manager'), 
('klad','klad');


