-- SiteOpeningHours ----------------------------------------------------------
-- When a site is open, in local time. A day with no row is a day it is closed.
-- weekday matches DayOfWeek in C#: 0 is Sunday and 6 is Saturday.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS SiteOpeningHours
(
    siteId   INT UNSIGNED     NOT NULL,
    weekday  TINYINT UNSIGNED NOT NULL,
    opensAt  TIME             NOT NULL,
    closesAt TIME             NOT NULL,

    PRIMARY KEY (siteId, weekday),
    CONSTRAINT fk_SiteOpeningHours_Sites
        FOREIGN KEY (siteId) REFERENCES Sites (siteId) ON DELETE CASCADE,
    CONSTRAINT ck_SiteOpeningHours_weekday
        CHECK (weekday <= 6),
    CONSTRAINT ck_SiteOpeningHours_closesAt
        CHECK (closesAt > opensAt)
);
