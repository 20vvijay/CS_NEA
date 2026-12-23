-- Items ---------------------------------------------------------------------
-- Sample items so the procurement request page has something to choose from.
-- The retail prices are made up. INSERT IGNORE against the unique key makes
-- this safe to run repeatedly.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO Items (itemName, itemType, itemCategory, valueOfMeasure, unitOfMeasure, retailPrice)
VALUES ('Apples', 'Apple', 'Fruit', 1, 'kg', 2.50),
       ('Bananas', 'Banana', 'Fruit', 1, 'kg', 1.40),
       ('Carrots', 'Carrot', 'Vegetable', 1, 'kg', 1.00),
       ('Semi-skimmed milk', 'Milk', 'Dairy', 2, 'l', 1.90),
       ('Basmati rice', 'Rice', 'Dry goods', 5, 'kg', 11.00);
