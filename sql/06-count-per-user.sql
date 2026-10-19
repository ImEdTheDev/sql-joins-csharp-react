-- Video 2: purchases and total spent per user (GROUP BY).

-- ❌ The bug: COUNT(*) counts rows. With LEFT JOIN, Sophia and Olivia still get one row
-- (full of NULL), so they show 1 purchase instead of 0. And SUM of no amounts is NULL.
SELECT
    u.Id,
    u.Name,
    COUNT(*)      AS PurchaseCount,   -- Sophia: 1, Olivia: 1  ✗
    SUM(p.Amount) AS TotalSpent       -- Sophia: NULL, Olivia: NULL
FROM Users AS u
LEFT JOIN Purchases AS p
    ON u.Id = p.UserId
GROUP BY u.Id, u.Name;

-- ✅ The fix: count a column from the purchases table (COUNT skips NULL)
-- and turn empty totals into 0 with COALESCE.
SELECT
    u.Id,
    u.Name,
    COUNT(p.Id)                AS PurchaseCount,  -- Sophia: 0, Olivia: 0
    COALESCE(SUM(p.Amount), 0) AS TotalSpent      -- Sophia: 0.00, Olivia: 0.00
FROM Users AS u
LEFT JOIN Purchases AS p
    ON u.Id = p.UserId
GROUP BY u.Id, u.Name
ORDER BY TotalSpent DESC;
