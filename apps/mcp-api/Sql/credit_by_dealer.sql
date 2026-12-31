SELECT
    Dealer,
    COUNT(*) AS Licenses,
    SUM(CurrentBalance) AS TotalCredit
FROM Licenses
GROUP BY Dealer
ORDER BY TotalCredit DESC, Dealer;
