-- Made-up data, used only when no connection string is set.
CREATE TABLE Licenses (
    Dealer         TEXT NOT NULL,
    KitsVersion    TEXT NULL,
    CurrentBalance REAL NOT NULL
);

INSERT INTO Licenses (Dealer, KitsVersion, CurrentBalance) VALUES
    ('Example Interiors', '4.0.25', 100.00),
    ('Example Interiors', '4.0.25', 87.50),
    ('Example Interiors', '4.0.20', 15.00),
    ('Sample Furniture',  '4.0.25', 99.80),
    ('Sample Furniture',  NULL,     100.00),
    ('Demo Office Co',    '3.1.48', -20.00),
    ('Demo Office Co',    '4.0.20', 62.25),
    ('Test Workspaces',   '3.1.48', 100.00);
