CREATE DATABASE BookStore;
GO

USE BookStore;
GO

-- Genres Table
CREATE TABLE Genres
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

-- Books Table
CREATE TABLE Books
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Author NVARCHAR(100) NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    Stock INT NOT NULL
);

-- Many-to-Many Relationship between Books and Genres
CREATE TABLE BookGenres
(
    BookId INT NOT NULL,
    GenreId INT NOT NULL,
    PRIMARY KEY (BookId, GenreId),
    CONSTRAINT FK_BookGenres_Books FOREIGN KEY (BookId) REFERENCES Books(Id) ON DELETE CASCADE,
    CONSTRAINT FK_BookGenres_Genres FOREIGN KEY (GenreId) REFERENCES Genres(Id) ON DELETE CASCADE
);

-- Customers Table
CREATE TABLE Customers
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL
);

-- Orders Table
CREATE TABLE Orders
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    OrderDate DATETIME2 DEFAULT GETDATE(),
    TotalAmount DECIMAL(18, 2) NOT NULL,
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

-- Order Items Table
CREATE TABLE OrderItems
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    BookId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL,
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Books FOREIGN KEY (BookId) REFERENCES Books(Id)
);

-- Seed Data
INSERT INTO Genres
    (Name)
VALUES
    ('Fiction'),
    ('Sci-Fi'),
    ('Technology'),
    ('Business');

INSERT INTO Customers
    (Name, Email)
VALUES
    ('John Doe', 'john.doe@example.com');

INSERT INTO Books
    (Title, Author, Price, Stock)
VALUES
    ('The Pragmatic Programmer', 'Andy Hunt', 49.99, 100),
    ('Dune', 'Frank Herbert', 19.99, 50),
    ('Clean Code', 'Robert C. Martin', 39.99, 80);

-- Map Books to Genres
DECLARE @BookId INT;
DECLARE @GenreId INT;

-- Pragmatic Programmer -> Technology
SELECT @BookId = Id
FROM Books
WHERE Title = 'The Pragmatic Programmer';
SELECT @GenreId = Id
FROM Genres
WHERE Name = 'Technology';
INSERT INTO BookGenres
    (BookId, GenreId)
VALUES
    (@BookId, @GenreId);

-- Dune -> Sci-Fi & Fiction
SELECT @BookId = Id
FROM Books
WHERE Title = 'Dune';
SELECT @GenreId = Id
FROM Genres
WHERE Name = 'Sci-Fi';

INSERT INTO BookGenres (BookId, GenreId) VALUES (@BookId, @GenreId);

SELECT @GenreId = Id
FROM Genres
WHERE Name = 'Fiction';

INSERT INTO BookGenres (BookId, GenreId) VALUES (@BookId, @GenreId);
