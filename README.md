```
-- Блок №1

-- 1. Вывести тз таблицы Customers все записи где City  = London
SELECT * 
FROM Customers
WHERE City = 'London';

-- 2. Получить сумму по полю Price из таблицы Products
SELECT SUM(Price) AS TotalPrice 
FROM Products;

-- 3. Используя таблицы Orders, OrderDetails и Products вывести номер заказа и наименование продукта 
SELECT od.OrderID, p.ProductName
FROM OrderDetails AS od
JOIN Products AS p ON p.ProductID = od.ProductID
ORDER BY od.OrderID;

-- Строго через 3 таблицы
SELECT o.OrderID, p.ProductName
FROM Orders AS o
JOIN OrderDetails AS od ON od.OrderID = o.OrderID
JOIN Products AS p ON p.ProductID = od.ProductID
ORDER BY o.OrderID, p.ProductName;

-- Блок №2

-- 1. Получить все записи из таблицы Operations у которых Registering Date находится в промежутке между 1 октября 2023 и 31 октября 2023
SELECT *
FROM Operations
WHERE "Registering Date" BETWEEN '2023-10-01' AND '2023-10-31 23:59:59';

-- 2. Используя таблицы Operations и Items вывести список операций и Article c Brand для каждого товара
SELECT o."Registering Date",
       o.ItemNumber,
       o."Customer No_",
       o.Project,
       o."Location Code",
       o."Unit of Measure Code",
       o.Quantity,
       i.Article,
       i.Brand
FROM Operations AS o
JOIN Items AS i ON i.ItemNumber = o.ItemNumber;

-- 3. Используя таблицы Operations и Items найти все товары по которым не было ни одной операции
SELECT i.ItemNumber,
       i.Article,
       i.Description,
       i.Brand
FROM Items AS i
LEFT JOIN Operations AS o ON o.ItemNumber = i.ItemNumber
WHERE o.ItemNumber IS NULL;

-- 4. Отсортировать строки в таблице Operations по полю Quantity по возрастанию 
SELECT *
FROM Operations
ORDER BY Quantity ASC;

-- 5. Получить список уникальных ItemNumber из таблицы Operations для Registering Date более 1.12.23
SELECT DISTINCT ItemNumber
FROM Operations
WHERE "Registering Date" > '2023-12-01'

-- 6. Вывести из таблицы Operations и Items поля Article и Quantity с суммой по полю Quantity
SELECT i.Article,
       SUM(o.Quantity) AS TotalQuantity
FROM Operations AS o
JOIN Items AS i ON i.ItemNumber = o.ItemNumber
GROUP BY i.Article;
```
