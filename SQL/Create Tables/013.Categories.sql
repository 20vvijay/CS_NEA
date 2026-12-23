-- Categories ----------------------------------------------------------------
-- Product grouping, self referencing so Chocolate can sit under Confectionery.
-- isHighTheftRisk drives the spot counts the owner already does by instinct on
-- things like baby milk powder; isSeasonal marks the ranges, such as greeting
-- cards, that are planned around an occasion rather than reordered weekly.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Categories
(
    categoryId       INT UNSIGNED NOT NULL AUTO_INCREMENT,
    categoryName     VARCHAR(60)  NOT NULL,
    parentCategoryId INT UNSIGNED NULL,
    isSeasonal       BOOLEAN      NOT NULL DEFAULT FALSE,
    isHighTheftRisk  BOOLEAN      NOT NULL DEFAULT FALSE

    PRIMARY KEY (categoryId),
    UNIQUE KEY ux_Categories_categoryName (categoryName),
    KEY ix_Categories_parentCategoryId (parentCategoryId),
    CONSTRAINT fk_Categories_Parent
        FOREIGN KEY (parentCategoryId) REFERENCES Categories (categoryId) ON DELETE SET NULL
)
