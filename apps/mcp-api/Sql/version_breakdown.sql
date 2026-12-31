SELECT
    COALESCE(KitsVersion, 'N/A') AS KitsVersion,
    COUNT(*) AS Licenses
FROM Licenses
WHERE @dealer IS NULL OR Dealer = @dealer
GROUP BY COALESCE(KitsVersion, 'N/A')
ORDER BY Licenses DESC, KitsVersion;
