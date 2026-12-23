-- Items ---------------------------------------------------------------------
-- Sample items so the procurement request page has something to choose from.
-- INSERT IGNORE against the unique name makes this safe to run repeatedly.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO Items (itemName, itemType, itemCategory, valueOfMeasure, unitOfMeasure)
VALUES ('Apples 1 kg', 'Apple', 'Fruit', 1, 'kg'),
       ('Bananas 1 kg', 'Banana', 'Fruit', 1, 'kg'),
       ('Carrots 1 kg', 'Carrot', 'Vegetable', 1, 'kg'),
       ('Semi-skimmed milk 2 l', 'Milk', 'Dairy', 2, 'l'),
       ('Basmati rice 5 kg', 'Rice', 'Dry goods', 5, 'kg');
