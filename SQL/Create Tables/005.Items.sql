-- Items ---------------------------------------------------------------------
-- One row per item that can be put on a procurement request. An item does not
-- point at a supplier, because the same item can be bought from several: who
-- sells it, and for how much, lives in ItemSuppliers.
-- valueOfMeasure is the pack size in unitOfMeasure, so a 500 g pack has
-- valueOfMeasure = 500 and unitOfMeasure = 'g'. Name, brand and size together
-- identify an item, so the same milk can be listed in 1 l and 2 l bottles.
-- brand is empty rather than NULL when there is none, because a unique key
-- treats every NULL as different and would let duplicates in.
-- retailPrice is what the shop sells the item for, used for the profit margin.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Items
(
    itemId         INT UNSIGNED   NOT NULL AUTO_INCREMENT,
    itemName       VARCHAR(120)   NOT NULL,
    brand          VARCHAR(60)    NOT NULL DEFAULT '',
    itemType       VARCHAR(60)    NULL,
    itemCategory   VARCHAR(60)    NULL,
    valueOfMeasure DECIMAL(10, 3) NOT NULL,
    unitOfMeasure  VARCHAR(20)    NOT NULL,
    retailPrice    DECIMAL(10, 2) NULL,
    bestBeforeDate DATE           NULL,
    expiryDate     DATE           NULL,

    PRIMARY KEY (itemId),
    UNIQUE KEY ux_Items_identity (itemName, brand, valueOfMeasure, unitOfMeasure)
);
