-- VS Code-da mövcud TourAppDb bağlantısında işlədin. Yalnız oxuyur.
USE [TourAppDb];
GO
WITH CheckedTours AS
(
    SELECT Id, Name, Destination, StartDate, Price, Capacity,
           COUNT(*) OVER (
               PARTITION BY Name COLLATE Turkish_100_CI_AS,
                            Destination COLLATE Turkish_100_CI_AS,
                            StartDate, Price, Capacity
           ) AS Copies
    FROM dbo.Tours
)
SELECT * FROM CheckedTours WHERE Copies > 1 ORDER BY Name, StartDate, Id;
