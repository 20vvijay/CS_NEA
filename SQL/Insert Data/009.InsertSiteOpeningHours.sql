-- SiteOpeningHours ----------------------------------------------------------
-- Sample hours, made up: every sample branch is open 08:00 to 18:00 from Monday
-- to Saturday and closed on Sunday.
-- ---------------------------------------------------------------------------
INSERT IGNORE INTO SiteOpeningHours (siteId, weekday, opensAt, closesAt)
SELECT s.siteId, d.weekday, '08:00:00', '18:00:00'
FROM Sites s
         CROSS JOIN (SELECT 1 AS weekday
                     UNION ALL SELECT 2
                     UNION ALL SELECT 3
                     UNION ALL SELECT 4
                     UNION ALL SELECT 5
                     UNION ALL SELECT 6) d
WHERE s.siteName = 'Sample branch';
