-- SiteOpeningHours ----------------------------------------------------------
-- Sample hours, made up: every 'Sample branch' is open 08:00 to 18:00 from
-- Monday to Saturday and closed on Sunday. The other branches show hours that
-- last past midnight.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO SiteOpeningHours (siteId, opensWeekday, opensAt, closesWeekday, closesAt)
SELECT s.siteId, d.weekday, '08:00:00', d.weekday, '18:00:00'
FROM Sites s
         CROSS JOIN (SELECT 1 AS weekday
                     UNION ALL SELECT 2
                     UNION ALL SELECT 3
                     UNION ALL SELECT 4
                     UNION ALL SELECT 5
                     UNION ALL SELECT 6) d
WHERE s.siteName = 'Sample branch';

-- Sunday 10:00 to Monday 23:00.
INSERT IGNORE INTO SiteOpeningHours (siteId, opensWeekday, opensAt, closesWeekday, closesAt)
SELECT siteId, 0, '10:00:00', 1, '23:00:00'
FROM Sites
WHERE siteName = 'Sample weekend branch';

-- Friday and Saturday nights, 20:00 to 04:00 the next morning.
INSERT IGNORE INTO SiteOpeningHours (siteId, opensWeekday, opensAt, closesWeekday, closesAt)
SELECT s.siteId, d.opensWeekday, '20:00:00', d.closesWeekday, '04:00:00'
FROM Sites s
         CROSS JOIN (SELECT 5 AS opensWeekday, 6 AS closesWeekday
                     UNION ALL SELECT 6, 0) d
WHERE s.siteName = 'Sample overnight branch';

-- Always open.
INSERT IGNORE INTO SiteOpeningHours (siteId, opensWeekday, opensAt, closesWeekday, closesAt)
SELECT siteId, 1, '00:00:00', 1, '00:00:00'
FROM Sites
WHERE siteName = 'Sample 24 hour branch';
