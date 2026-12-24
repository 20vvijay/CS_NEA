-- ItemSuppliers -------------------------------------------------------------
-- Resolves the many-to-many between Items and Suppliers, and holds the price
-- that supplier charges for that item and any discount off it, as a percentage.
-- isRetailPricePrinted says whether the pack comes with a retail price printed
-- on its label, which stops the shop from choosing its own price.
-- Both foreign keys cascade so deleting an item or a supplier cannot leave an
-- orphaned row.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS ItemSuppliers
(
    itemId               INT UNSIGNED   NOT NULL,
    supplierId           INT UNSIGNED   NOT NULL,
    price                DECIMAL(10, 2) NOT NULL,
    discountPercent      DECIMAL(5, 2)  NOT NULL DEFAULT 0,
    isRetailPricePrinted BOOLEAN        NOT NULL DEFAULT FALSE,

    PRIMARY KEY (itemId, supplierId),
    KEY ix_ItemSuppliers_supplierId (supplierId),
    CONSTRAINT fk_ItemSuppliers_Items
        FOREIGN KEY (itemId) REFERENCES Items (itemId) ON DELETE CASCADE,
    CONSTRAINT fk_ItemSuppliers_Suppliers
        FOREIGN KEY (supplierId) REFERENCES Suppliers (supplierId) ON DELETE CASCADE,
    CONSTRAINT ck_ItemSuppliers_discountPercent
        CHECK (discountPercent BETWEEN 0 AND 100)
);
