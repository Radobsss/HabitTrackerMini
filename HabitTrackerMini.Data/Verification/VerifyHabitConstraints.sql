-- Run on a SQL Server database after applying the EF Core migrations.
-- The sample rows are rolled back whether the checks pass or fail.
SET NOCOUNT ON;
SET XACT_ABORT OFF;

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO dbo.HabitCategories ([Name])
    VALUES (CONVERT(nvarchar(36), NEWID()));
    DECLARE @CategoryId int = CONVERT(int, SCOPE_IDENTITY());

    INSERT INTO dbo.Habits ([Name], CategoryId, WeeklyGoal, [Description], IsActive)
    VALUES (N'Reading', @CategoryId, 1, N'', 1);
    DECLARE @ReadingId int = CONVERT(int, SCOPE_IDENTITY());

    INSERT INTO dbo.Habits ([Name], CategoryId, WeeklyGoal, [Description], IsActive)
    VALUES (N'Writing', @CategoryId, 7, N'', 1);
    DECLARE @WritingId int = CONVERT(int, SCOPE_IDENTITY());

    INSERT INTO dbo.HabitEntries (HabitId, [Date])
    VALUES (@ReadingId, '20261123'), (@ReadingId, '20261124'), (@WritingId, '20261123');

    BEGIN TRY
        INSERT INTO dbo.HabitEntries (HabitId, [Date]) VALUES (@ReadingId, '20261123');
        THROW 50010, 'The same habit was recorded twice on one date.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (2601, 2627)
            OR ERROR_MESSAGE() NOT LIKE '%IX_HabitEntries_HabitId_Date%'
            THROW;
    END CATCH;

    BEGIN TRY
        UPDATE dbo.Habits SET WeeklyGoal = 8 WHERE Id = @ReadingId;
        THROW 50011, 'An invalid weekly goal was accepted.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() <> 547 OR ERROR_MESSAGE() NOT LIKE '%CK_Habits_WeeklyGoal%'
            THROW;
    END CATCH;

    BEGIN TRY
        DELETE FROM dbo.HabitCategories WHERE Id = @CategoryId;
        THROW 50012, 'Deleting a category left habits without a valid category.', 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() <> 547 OR ERROR_MESSAGE() NOT LIKE '%FK_Habits_HabitCategories_CategoryId%'
            THROW;
    END CATCH;

    IF (SELECT COUNT(*) FROM dbo.Habits WHERE CategoryId = @CategoryId) <> 2
        OR (SELECT COUNT(*) FROM dbo.HabitEntries WHERE HabitId IN (@ReadingId, @WritingId)) <> 3
        THROW 50013, 'The expected sample relations were not found.', 1;

    ROLLBACK TRANSACTION;
    PRINT 'Habit constraint checks passed.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
