-- Items ---------------------------------------------------------------------
-- Sample items so the procurement request page has something to choose from.
-- The retail prices are made up. INSERT IGNORE against the unique key makes
-- this safe to run repeatedly.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO Items (itemName, brand, itemType, itemCategory, valueOfMeasure, unitOfMeasure, retailPrice)
VALUES ('Apples', '', 'Apple', 'Fruit', 1, 'kg', 2.50),
       ('Bananas', '', 'Banana', 'Fruit', 1, 'kg', 1.40),
       ('Grapes', '', 'Grape', 'Fruit', 500, 'g', 2.75),
       ('Oranges', '', 'Orange', 'Fruit', 1, 'kg', 2.40),
       ('Carrots', '', 'Carrot', 'Vegetable', 1, 'kg', 1.00),
       ('Onions', '', 'Onion', 'Vegetable', 1, 'kg', 1.20),
       ('Potatoes', '', 'Potato', 'Vegetable', 2.5, 'kg', 2.60),
       ('Tomatoes', '', 'Tomato', 'Vegetable', 500, 'g', 1.50),
       ('Butter', 'Anchor', 'Butter', 'Dairy', 250, 'g', 2.60),
       ('Cheddar cheese', 'Cathedral City', 'Cheese', 'Dairy', 400, 'g', 4.25),
       ('Eggs', '', 'Egg', 'Dairy', 12, 'eggs', 3.20),
       ('Semi-skimmed milk', '', 'Milk', 'Dairy', 2, 'l', 1.90),
       ('Basmati rice', '', 'Rice', 'Dry goods', 5, 'kg', 11.00),
       ('Granulated sugar', 'Tate & Lyle', 'Sugar', 'Dry goods', 1, 'kg', 1.35),
       ('Pasta', 'Napolina', 'Pasta', 'Dry goods', 500, 'g', 1.30),
       ('Plain flour', 'Homepride', 'Flour', 'Dry goods', 1.5, 'kg', 1.60),
       ('Baked beans', 'Heinz', 'Beans', 'Tinned food', 415, 'g', 1.50),
       ('Chopped tomatoes', 'Napolina', 'Tomato', 'Tinned food', 400, 'g', 1.10),
       ('Tuna chunks', 'John West', 'Tuna', 'Tinned food', 145, 'g', 1.70),
       ('Cola', 'Coca-Cola', 'Soft drink', 'Drinks', 2, 'l', 2.35),
       ('Cola', 'Pepsi Max', 'Soft drink', 'Drinks', 2, 'l', 2.00),
       ('Orange juice', 'Tropicana', 'Juice', 'Drinks', 1, 'l', 2.20),
       ('Tea bags', 'PG Tips', 'Tea', 'Drinks', 80, 'bags', 3.50),
       ('Crisps', 'Walkers', 'Crisps', 'Snacks', 6, 'packs', 2.25),
       ('Digestive biscuits', 'McVitie''s', 'Biscuits', 'Snacks', 360, 'g', 1.90),
       ('Toilet roll', 'Andrex', 'Toilet roll', 'Household', 9, 'rolls', 5.50),
       ('Washing-up liquid', 'Fairy', 'Cleaning', 'Household', 500, 'ml', 1.60);
