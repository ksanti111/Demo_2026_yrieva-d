-- ============================================
-- УНИВЕРСАЛЬНЫЙ СКРИПТ ДЛЯ ЛЮБОГО МАГАЗИНА
-- ============================================

-- 1. СОЗДАНИЕ БАЗЫ ДАННЫХ
-- 🔧 ЗДЕСЬ МЕНЯЙ: BookStore → Название_твоего_магазина
CREATE DATABASE BookStore;
GO

-- 2. ПЕРЕКЛЮЧАЕМСЯ НА НОВУЮ БД
USE BookStore;
GO

-- ============================================
-- 3. ТАБЛИЦА ПОЛЬЗОВАТЕЛЕЙ (НЕ МЕНЯЕТСЯ)
-- ============================================
CREATE TABLE Users (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Админ', 'Менеджер', 'Клиент', 'Гость'))
);
GO

-- ============================================
-- 4. ТАБЛИЦА ТОВАРОВ (УНИВЕРСАЛЬНАЯ)
-- 🔧 ЕСЛИ ДРУГОЙ ТОВАР - НАЗВАНИЯ ПОЛЕЙ НЕ МЕНЯЙ!
--    МЕНЯЙ ТОЛЬКО ДАННЫЕ В INSERT
-- ============================================
CREATE TABLE Products (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Category NVARCHAR(100),
    Description NVARCHAR(MAX),
    Manufacturer NVARCHAR(100),
    Supplier NVARCHAR(100),
    Price DECIMAL(18,2) NOT NULL,
    Unit NVARCHAR(20),
    QuantityInStock INT NOT NULL,
    Discount DECIMAL(5,2) DEFAULT 0,
    ImagePath NVARCHAR(500)
);
GO

-- ============================================
-- 5. ТАБЛИЦА ЗАКАЗОВ (НЕ МЕНЯЕТСЯ)
-- ============================================
CREATE TABLE Orders (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    ProductID INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    Quantity INT NOT NULL,
    
    -- ВНЕШНИЕ КЛЮЧИ
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) REFERENCES Users(ID),
    CONSTRAINT FK_Orders_Products FOREIGN KEY (ProductID) REFERENCES Products(ID)
);
GO

-- ============================================
-- 6. ЗАПОЛНЕНИЕ ДАННЫМИ (ТЕСТОВЫЕ)
-- ============================================

-- 6.1. Пользователи (НЕ МЕНЯЙ!)
INSERT INTO Users (Login, Password, FullName, Role) VALUES 
('admin', 'admin123', 'Иванов Иван Иванович', 'Админ'),
('manager', 'man123', 'Петров Петр Петрович', 'Менеджер'),
('client', 'cli123', 'Сидоров Сидор Сидорович', 'Клиент');
GO

-- 6.2. Товары
-- 🔧 ЗДЕСЬ МЕНЯЙ! Вместо книг вставь свои товары
INSERT INTO Products (Name, Category, Price, QuantityInStock, Discount) VALUES 
('Война и мир', 'Классика', 500.00, 10, 0),
('Гарри Поттер', 'Фэнтези', 700.00, 0, 30),
('Мастер и Маргарита', 'Классика', 450.00, 5, 15);
GO

-- 6.3. Пример заказа
INSERT INTO Orders (UserID, ProductID, Quantity) VALUES (2, 1, 2);
GO

-- ============================================
-- 7. ПРОВЕРКА (ВЫВЕДИ ДАННЫЕ)
-- ============================================
SELECT * FROM Users;
SELECT * FROM Products;
SELECT * FROM Orders;
GO