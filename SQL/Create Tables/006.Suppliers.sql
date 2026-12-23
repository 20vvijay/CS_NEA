-- Suppliers -----------------------------------------------------------------
-- A business that items can be bought from, and how to get in touch with it.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Suppliers
(
    supplierId   INT UNSIGNED NOT NULL AUTO_INCREMENT,
    supplierName VARCHAR(120) NOT NULL,
    emailAddress VARCHAR(255) NULL,
    phone        VARCHAR(30)  NULL,
    webUrl       VARCHAR(255) NULL,

    PRIMARY KEY (supplierId),
    UNIQUE KEY ux_Suppliers_supplierName (supplierName)
);
