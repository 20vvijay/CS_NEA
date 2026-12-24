-- Suppliers -----------------------------------------------------------------
-- Sample suppliers. Contact details are left empty to be filled in for real.
-- INSERT IGNORE against the unique name makes this safe to run repeatedly.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO Suppliers (supplierName)
VALUES ('Booker'),
       ('Dhamecha'),
       ('Bestway'),
       ('Costco'),
       ('Parfetts');
