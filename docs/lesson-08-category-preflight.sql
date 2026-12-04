-- Run on the intended Development database (CampusEventsDb). Both queries should return no rows.
SELECT LTRIM(RTRIM([Name])) COLLATE SQL_Latin1_General_CP1_CI_AS AS CandidateName, COUNT(*) AS MatchingRows
FROM dbo.Categories
GROUP BY LTRIM(RTRIM([Name])) COLLATE SQL_Latin1_General_CP1_CI_AS
HAVING COUNT(*) > 1;

SELECT Id, [Name], DATALENGTH([Name]) / 2 AS NameCodeUnits
FROM dbo.Categories
WHERE DATALENGTH([Name]) / 2 > 100;
