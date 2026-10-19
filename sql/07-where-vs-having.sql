-- Video 2: "which users spent more than $100?"

-- WHERE filters rows BEFORE grouping: only purchases over $100 are left (the Monitor),
-- so James shows 249.99, one purchase.
SELECT u.Name, SUM(p.Amount) AS TotalSpent
FROM Users AS u
JOIN Purchases AS p ON u.Id = p.UserId
WHERE p.Amount > 100
GROUP BY u.Id, u.Name;

-- HAVING filters groups AFTER aggregation: it checks each user's total.
-- James is the only user above $100, with 329.98.
SELECT u.Name, SUM(p.Amount) AS TotalSpent
FROM Users AS u
JOIN Purchases AS p ON u.Id = p.UserId
GROUP BY u.Id, u.Name
HAVING SUM(p.Amount) > 100;
