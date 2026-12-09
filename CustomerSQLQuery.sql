SELECT TOP (1000) [CustomerID]
      ,[CustomerName]
      ,[City]
  FROM [CustomerDB].[dbo].[Customers]
  SELECT
    C.CustomerID,
    C.CustomerName,
    C.City
FROM Customers C
LEFT JOIN Orders O
ON C.CustomerID = O.CustomerID
WHERE O.OrderID IS NULL;

SELECT
    C.CustomerName,
    COUNT(O.OrderID) AS TotalOrders,
    COALESCE(SUM(O.Amount), 0) AS TotalAmountSpent
FROM Customers C
LEFT JOIN Orders O
ON C.CustomerID = O.CustomerID
GROUP BY C.CustomerID, C.CustomerName;