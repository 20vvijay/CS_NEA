-- ProcurementRequests -------------------------------------------------------
-- One submitted request: who asked and when. What they asked for is in
-- ProcurementRequestItems.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS ProcurementRequests
(
    procurementRequestId INT UNSIGNED NOT NULL AUTO_INCREMENT,
    requestedByUserId    INT          NOT NULL,
    createdUtc           DATETIME     NOT NULL,

    PRIMARY KEY (procurementRequestId),
    KEY ix_ProcurementRequests_requestedByUserId (requestedByUserId),
    CONSTRAINT fk_ProcurementRequests_Users
        FOREIGN KEY (requestedByUserId) REFERENCES Users (id)
);
