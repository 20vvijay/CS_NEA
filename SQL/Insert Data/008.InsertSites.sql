-- Sites ---------------------------------------------------------------------
-- One ordinary sample branch per supplier, and three further away with unusual
-- opening hours. The distances are made up: replace them with the real branches
-- and their distance from the shop.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample branch', 4.5
FROM Suppliers
WHERE supplierName = 'Booker';

INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample branch', 9
FROM Suppliers
WHERE supplierName = 'Dhamecha';

INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample branch', 6
FROM Suppliers
WHERE supplierName = 'Bestway';

INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample branch', 11
FROM Suppliers
WHERE supplierName = 'Costco';

INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample branch', 7.5
FROM Suppliers
WHERE supplierName = 'Parfetts';

INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample weekend branch', 12
FROM Suppliers
WHERE supplierName = 'Booker';

INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample overnight branch', 14
FROM Suppliers
WHERE supplierName = 'Dhamecha';

INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample 24 hour branch', 20
FROM Suppliers
WHERE supplierName = 'Booker';
