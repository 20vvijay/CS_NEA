-- Sites ---------------------------------------------------------------------
-- One sample branch per supplier. The distances are made up: replace them with
-- the real branches and their distance from the shop.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample branch', 4.5
FROM Suppliers
WHERE supplierName = 'Booker';

INSERT IGNORE INTO Sites (supplierId, siteName, distanceMiles)
SELECT supplierId, 'Sample branch', 9
FROM Suppliers
WHERE supplierName = 'Dhamecha';
