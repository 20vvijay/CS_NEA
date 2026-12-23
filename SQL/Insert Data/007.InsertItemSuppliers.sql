-- ItemSuppliers -------------------------------------------------------------
-- Sample prices and discounts, all made up: replace them with real ones. Both
-- sides are looked up by name so the links survive any id ordering.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent)
SELECT i.itemId, s.supplierId, 1.70, 0
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Booker'
WHERE i.itemName = 'Apples';

INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent)
SELECT i.itemId, s.supplierId, 0.95, 0
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Booker'
WHERE i.itemName = 'Bananas';

INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent)
SELECT i.itemId, s.supplierId, 0.60, 10
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Booker'
WHERE i.itemName = 'Carrots';

INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent)
SELECT i.itemId, s.supplierId, 1.45, 0
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Booker'
WHERE i.itemName = 'Semi-skimmed milk';

INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent)
SELECT i.itemId, s.supplierId, 8.50, 0
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Booker'
WHERE i.itemName = 'Basmati rice';

INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent)
SELECT i.itemId, s.supplierId, 1.60, 0
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Dhamecha'
WHERE i.itemName = 'Apples';

INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent)
SELECT i.itemId, s.supplierId, 8.20, 15
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Dhamecha'
WHERE i.itemName = 'Basmati rice';
