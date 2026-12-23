-- Sites ---------------------------------------------------------------------
-- A branch of a supplier that can be visited. distanceMiles is the one-way
-- road distance from the shop.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Sites
(
    siteId        INT UNSIGNED  NOT NULL AUTO_INCREMENT,
    supplierId    INT UNSIGNED  NOT NULL,
    siteName      VARCHAR(120)  NOT NULL,
    postcode      VARCHAR(10)   NULL,
    distanceMiles DECIMAL(6, 2) NOT NULL,

    PRIMARY KEY (siteId),
    UNIQUE KEY ux_Sites_supplierId_siteName (supplierId, siteName),
    CONSTRAINT fk_Sites_Suppliers
        FOREIGN KEY (supplierId) REFERENCES Suppliers (supplierId) ON DELETE CASCADE
);
