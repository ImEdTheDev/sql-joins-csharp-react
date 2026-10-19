-- ⚠ SPOILER: solution to the challenge at the end of video 2.
-- "List the users who have exactly one purchase" with LEFT JOIN + GROUP BY + HAVING.
--
-- COUNT(p.Id), not COUNT(*): otherwise Sophia and Olivia (one NULL row each) would count as 1.
-- Result: Emma (1) and Liam (4).

SELECT
    u.Id,
    u.Name
FROM Users AS u
LEFT JOIN Purchases AS p
    ON u.Id = p.UserId
GROUP BY u.Id, u.Name
HAVING COUNT(p.Id) = 1;
