-- ItemSuppliers -------------------------------------------------------------
-- Sample links: Booker sells everything, Dhamecha only the dry goods. Prices
-- are left empty until real ones are known. Both sides are looked up by name
-- so the links survive any id ordering.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO ItemSuppliers (itemId, supplierId)
SELECT i.itemId, s.supplierId
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Booker';

INSERT IGNORE INTO ItemSuppliers (itemId, supplierId)
SELECT i.itemId, s.supplierId
FROM Items i
         JOIN Suppliers s ON s.supplierName = 'Dhamecha'
WHERE i.itemCategory = 'Dry goods';
