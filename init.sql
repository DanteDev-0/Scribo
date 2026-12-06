IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261116200244_InitialCreate'
)
BEGIN
    CREATE TABLE [LectureRecords] (
        [Id] int NOT NULL IDENTITY,
        [CourseName] nvarchar(100) NOT NULL,
        [Subject] nvarchar(200) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [FormattedNotes] nvarchar(max) NOT NULL,
        [UserId] nvarchar(50) NULL,
        CONSTRAINT [PK_LectureRecords] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261116200244_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261116200244_InitialCreate', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130193746_AddAsyncProcessingFields'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LectureRecords]') AND [c].[name] = N'FormattedNotes');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [LectureRecords] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [LectureRecords] ALTER COLUMN [FormattedNotes] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130193746_AddAsyncProcessingFields'
)
BEGIN
    ALTER TABLE [LectureRecords] ADD [AudioPath] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130193746_AddAsyncProcessingFields'
)
BEGIN
    ALTER TABLE [LectureRecords] ADD [CompletedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130193746_AddAsyncProcessingFields'
)
BEGIN
    ALTER TABLE [LectureRecords] ADD [ErrorMessage] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130193746_AddAsyncProcessingFields'
)
BEGIN
    ALTER TABLE [LectureRecords] ADD [RawTranscript] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130193746_AddAsyncProcessingFields'
)
BEGIN
    ALTER TABLE [LectureRecords] ADD [Status] nvarchar(20) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130193746_AddAsyncProcessingFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261130193746_AddAsyncProcessingFields', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205125713_AddedIsDeleteColumnForSoftDelete'
)
BEGIN
    ALTER TABLE [LectureRecords] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205125713_AddedIsDeleteColumnForSoftDelete'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261205125713_AddedIsDeleteColumnForSoftDelete', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205165719_addedToProgressTrack'
)
BEGIN
    ALTER TABLE [LectureRecords] ADD [Progress] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205165719_addedToProgressTrack'
)
BEGIN
    ALTER TABLE [LectureRecords] ADD [ProgressMessage] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205165719_addedToProgressTrack'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261205165719_addedToProgressTrack', N'8.0.34');
END;
GO

COMMIT;
GO

