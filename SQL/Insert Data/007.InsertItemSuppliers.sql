-- ItemSuppliers -------------------------------------------------------------
-- Sample prices and discounts, all made up: replace them with real ones. Both
-- sides are looked up by name so the links survive any id ordering. The columns
-- are price, discountPercent and isRetailPricePrinted.
-- ---------------------------------------------------------------------------
-- Booker
INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent, isRetailPricePrinted)
SELECT i.itemId, s.supplierId, 1.70, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Apples' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.95, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Bananas' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.60, 10, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Carrots' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.75, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Potatoes' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.95, 0, TRUE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Butter' AND i.brand = 'Anchor'
UNION ALL
SELECT i.itemId, s.supplierId, 3.10, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Cheddar cheese' AND i.brand = 'Cathedral City'
UNION ALL
SELECT i.itemId, s.supplierId, 2.30, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Eggs' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.45, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Semi-skimmed milk' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 8.50, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Basmati rice' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.98, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Granulated sugar' AND i.brand = 'Tate & Lyle'
UNION ALL
SELECT i.itemId, s.supplierId, 1.10, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Plain flour' AND i.brand = 'Homepride'
UNION ALL
SELECT i.itemId, s.supplierId, 0.99, 0, TRUE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Baked beans' AND i.brand = 'Heinz'
UNION ALL
SELECT i.itemId, s.supplierId, 1.15, 5, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Tuna chunks' AND i.brand = 'John West'
UNION ALL
SELECT i.itemId, s.supplierId, 1.65, 0, TRUE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Cola' AND i.brand = 'Coca-Cola'
UNION ALL
SELECT i.itemId, s.supplierId, 2.40, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Tea bags' AND i.brand = 'PG Tips'
UNION ALL
SELECT i.itemId, s.supplierId, 1.55, 0, TRUE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Crisps' AND i.brand = 'Walkers'
UNION ALL
SELECT i.itemId, s.supplierId, 1.05, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Booker' AND i.itemName = 'Washing-up liquid' AND i.brand = 'Fairy';

-- Dhamecha
INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent, isRetailPricePrinted)
SELECT i.itemId, s.supplierId, 1.60, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Apples' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.85, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Grapes' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.60, 5, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Oranges' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.70, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Onions' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.95, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Tomatoes' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 2.25, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Eggs' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 8.20, 15, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Basmati rice' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.85, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Pasta' AND i.brand = 'Napolina'
UNION ALL
SELECT i.itemId, s.supplierId, 1.05, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Plain flour' AND i.brand = 'Homepride'
UNION ALL
SELECT i.itemId, s.supplierId, 0.68, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Chopped tomatoes' AND i.brand = 'Napolina'
UNION ALL
SELECT i.itemId, s.supplierId, 1.60, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Orange juice' AND i.brand = 'Tropicana'
UNION ALL
SELECT i.itemId, s.supplierId, 2.30, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Tea bags' AND i.brand = 'PG Tips'
UNION ALL
SELECT i.itemId, s.supplierId, 1.25, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Dhamecha' AND i.itemName = 'Digestive biscuits' AND i.brand = 'McVitie''s';

-- Bestway
INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent, isRetailPricePrinted)
SELECT i.itemId, s.supplierId, 0.90, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Bananas' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.55, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Oranges' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.75, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Onions' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.95, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Butter' AND i.brand = 'Anchor'
UNION ALL
SELECT i.itemId, s.supplierId, 1.40, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Semi-skimmed milk' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 8.00, 5, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Basmati rice' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.88, 5, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Pasta' AND i.brand = 'Napolina'
UNION ALL
SELECT i.itemId, s.supplierId, 0.99, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Baked beans' AND i.brand = 'Heinz'
UNION ALL
SELECT i.itemId, s.supplierId, 1.65, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Cola' AND i.brand = 'Coca-Cola'
UNION ALL
SELECT i.itemId, s.supplierId, 1.25, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Cola' AND i.brand = 'Pepsi Max'
UNION ALL
SELECT i.itemId, s.supplierId, 2.45, 10, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Tea bags' AND i.brand = 'PG Tips'
UNION ALL
SELECT i.itemId, s.supplierId, 1.50, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Crisps' AND i.brand = 'Walkers'
UNION ALL
SELECT i.itemId, s.supplierId, 4.10, 5, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Bestway' AND i.itemName = 'Toilet roll' AND i.brand = 'Andrex';

-- Costco
INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent, isRetailPricePrinted)
SELECT i.itemId, s.supplierId, 1.45, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Apples' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.85, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Bananas' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.70, 5, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Grapes' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.60, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Potatoes' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.80, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Butter' AND i.brand = 'Anchor'
UNION ALL
SELECT i.itemId, s.supplierId, 2.10, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Eggs' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 0.90, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Baked beans' AND i.brand = 'Heinz'
UNION ALL
SELECT i.itemId, s.supplierId, 1.05, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Tuna chunks' AND i.brand = 'John West'
UNION ALL
SELECT i.itemId, s.supplierId, 1.50, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Cola' AND i.brand = 'Coca-Cola'
UNION ALL
SELECT i.itemId, s.supplierId, 1.15, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Digestive biscuits' AND i.brand = 'McVitie''s'
UNION ALL
SELECT i.itemId, s.supplierId, 3.90, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Toilet roll' AND i.brand = 'Andrex'
UNION ALL
SELECT i.itemId, s.supplierId, 0.98, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Costco' AND i.itemName = 'Washing-up liquid' AND i.brand = 'Fairy';

-- Parfetts
INSERT IGNORE INTO ItemSuppliers (itemId, supplierId, price, discountPercent, isRetailPricePrinted)
SELECT i.itemId, s.supplierId, 0.58, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Carrots' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.70, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Potatoes' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 1.00, 10, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Tomatoes' AND i.brand = ''
UNION ALL
SELECT i.itemId, s.supplierId, 3.20, 10, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Cheddar cheese' AND i.brand = 'Cathedral City'
UNION ALL
SELECT i.itemId, s.supplierId, 0.95, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Granulated sugar' AND i.brand = 'Tate & Lyle'
UNION ALL
SELECT i.itemId, s.supplierId, 1.02, 10, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Baked beans' AND i.brand = 'Heinz'
UNION ALL
SELECT i.itemId, s.supplierId, 0.70, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Chopped tomatoes' AND i.brand = 'Napolina'
UNION ALL
SELECT i.itemId, s.supplierId, 1.30, 10, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Cola' AND i.brand = 'Pepsi Max'
UNION ALL
SELECT i.itemId, s.supplierId, 1.55, 0, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Orange juice' AND i.brand = 'Tropicana'
UNION ALL
SELECT i.itemId, s.supplierId, 1.60, 10, FALSE FROM Items i, Suppliers s WHERE s.supplierName = 'Parfetts' AND i.itemName = 'Crisps' AND i.brand = 'Walkers';
