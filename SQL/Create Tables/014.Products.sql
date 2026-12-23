-- Products ------------------------------------------------------------------
-- One row per sellable item, identified at the till by barcode. A product is
-- deliberately independent of any supplier: the whole point of the system is
-- that the same tin can be bought from Booker one week and Dhamecha the next,
-- so supplier, pack size and price live in SupplierProducts instead.
-- unitSize is the size of a single selling unit in unitOfMeasure, so a 330ml
-- can is unitOfMeasure = 'Millilitre', unitSize = 330.
-- hasExpiryDate decides whether receiving the item must capture a date, which
-- is what makes stock rotation and the expiry alert possible.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Products
(
    productId         INT UNSIGNED   NOT NULL AUTO_INCREMENT,
    productName       VARCHAR(120)   NOT NULL,
    brand             VARCHAR(60)    NULL,
    categoryId        INT UNSIGNED   NOT NULL,
    unitOfMeasure     ENUM ('Each', 'Gram', 'Kilogram', 'Millilitre', 'Litre')
                                     NOT NULL DEFAULT 'Each',
    unitSize          DECIMAL(10, 3) NULL,
    retailPriceIncVat DECIMAL(10, 2) NULL,

    PRIMARY KEY (productId),
    UNIQUE KEY ux_Products_barcode (barcode),
    KEY ix_Products_categoryId (categoryId),
    KEY ix_Products_vatRateId (vatRateId),
    KEY ix_Products_productName (productName),
    CONSTRAINT fk_Products_Categories
        FOREIGN KEY (categoryId) REFERENCES Categories (categoryId),
    CONSTRAINT fk_Products_VatRates
        FOREIGN KEY (vatRateId) REFERENCES VatRates (vatRateId)
) ENGINE = InnoDB
  DEFAULT CHARSET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;
