-- SiteOpeningHours ----------------------------------------------------------
-- The periods a site is open for every week, in local time. A site can have
-- several, and is closed outside them. A period can last past midnight or for
-- several days, e.g. Sunday 10:00 to Monday 23:00. If it closes at an earlier
-- point in the week than it opens, that is in the following week. If both
-- points are the same, the site is always open.
-- Weekdays match DayOfWeek in C#: 0 is Sunday and 6 is Saturday.
-- ---------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS SiteOpeningHours
(
    siteId        INT UNSIGNED     NOT NULL,
    opensWeekday  TINYINT UNSIGNED NOT NULL,
    opensAt       TIME             NOT NULL,
    closesWeekday TINYINT UNSIGNED NOT NULL,
    closesAt      TIME             NOT NULL,

    PRIMARY KEY (siteId, opensWeekday, opensAt),
    CONSTRAINT fk_SiteOpeningHours_Sites
        FOREIGN KEY (siteId) REFERENCES Sites (siteId) ON DELETE CASCADE,
    CONSTRAINT ck_SiteOpeningHours_weekdays
        CHECK (opensWeekday <= 6 AND closesWeekday <= 6),
    -- A TIME column can hold more than a day, or less than nothing.
    CONSTRAINT ck_SiteOpeningHours_times
        CHECK (opensAt >= '00:00:00' AND opensAt < '24:00:00'
            AND closesAt >= '00:00:00' AND closesAt < '24:00:00')
);
