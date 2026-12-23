-- Items ---------------------------------------------------------------------
-- One row per item that can be put on a procurement request. An item does not
-- point at a supplier, because the same item can be bought from several: who
-- sells it, and for how much, lives in ItemSuppliers.
-- valueOfMeasure is the pack size in unitOfMeasure, so a 500 g pack has
-- valueOfMeasure = 500 and unitOfMeasure = 'g'.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Items
(
    itemId         INT UNSIGNED   NOT NULL AUTO_INCREMENT,
    itemName       VARCHAR(120)   NOT NULL,
    itemType       VARCHAR(60)    NULL,
    itemCategory   VARCHAR(60)    NULL,
    valueOfMeasure DECIMAL(10, 3) NULL,
    unitOfMeasure  VARCHAR(20)    NULL,
    bestBeforeDate DATE           NULL,
    expiryDate     DATE           NULL,

    PRIMARY KEY (itemId),
    UNIQUE KEY ux_Items_itemName (itemName)
);
