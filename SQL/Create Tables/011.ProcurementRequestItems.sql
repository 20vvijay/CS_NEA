-- ProcurementRequestItems ---------------------------------------------------
-- One item on a request: how many to buy, how many were still in stock when
-- the request was made (null if not given), and the last day the item can be
-- bought.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS ProcurementRequestItems
(
    procurementRequestId INT UNSIGNED NOT NULL,
    itemId               INT UNSIGNED NOT NULL,
    quantity             INT UNSIGNED NOT NULL,
    stockRemaining       INT UNSIGNED NULL,
    neededBy             DATE         NOT NULL,

    PRIMARY KEY (procurementRequestId, itemId),
    KEY ix_ProcurementRequestItems_itemId (itemId),
    CONSTRAINT fk_ProcurementRequestItems_ProcurementRequests
        FOREIGN KEY (procurementRequestId) REFERENCES ProcurementRequests (procurementRequestId) ON DELETE CASCADE,
    CONSTRAINT fk_ProcurementRequestItems_Items
        FOREIGN KEY (itemId) REFERENCES Items (itemId)
);
