SELECT TOP (1000) [OrderID]
      ,[CustomerID]
      ,[OrderDate]
      ,[Amount]
  FROM [CustomerDB].[dbo].[Orders]

  SELECT
    O.OrderID,
    C.CustomerName,
    C.City,
    O.Amount
FROM Customers C
INNER JOIN Orders O
ON C.CustomerID = O.CustomerID;