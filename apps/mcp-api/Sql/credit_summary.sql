SELECT
    COUNT(*) AS Licenses,
    COALESCE(SUM(CurrentBalance), 0) AS TotalCredit,
    COALESCE(SUM(CASE WHEN CurrentBalance <= 0 THEN 1 ELSE 0 END), 0) AS ZeroOrBelow,
    COALESCE(SUM(CASE WHEN CurrentBalance > 0 AND CurrentBalance <= 20 THEN 1 ELSE 0 END), 0) AS AboveZeroUpTo20
FROM Licenses
WHERE @dealer IS NULL OR Dealer = @dealer;
