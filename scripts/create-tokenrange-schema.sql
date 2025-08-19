-- Create TokenRange schema and table for TokenRangeService
-- This script should be run after the main database is created

-- Create the TokenRange schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'TokenRange')
BEGIN
    EXEC('CREATE SCHEMA [TokenRange]')
END
GO

-- Create the TokenRanges table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[TokenRange].[TokenRanges]') AND type in (N'U'))
BEGIN
    CREATE TABLE [TokenRange].[TokenRanges] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [MachineIdentifier] nvarchar(100) NOT NULL,
        [Start] bigint NOT NULL,
        [End] bigint NOT NULL,
        [CreatedOn] datetimeoffset NOT NULL,
        CONSTRAINT [PK_TokenRanges] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END
GO

-- Create indexes for performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[TokenRange].[TokenRanges]') AND name = N'IX_TokenRanges_MachineIdentifier')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_TokenRanges_MachineIdentifier] ON [TokenRange].[TokenRanges]
    (
        [MachineIdentifier] ASC
    )
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[TokenRange].[TokenRanges]') AND name = N'IX_TokenRanges_End')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_TokenRanges_End] ON [TokenRange].[TokenRanges]
    (
        [End] ASC
    )
END
GO

-- Insert initial range if table is empty
IF NOT EXISTS (SELECT * FROM [TokenRange].[TokenRanges])
BEGIN
    INSERT INTO [TokenRange].[TokenRanges] ([MachineIdentifier], [Start], [End], [CreatedOn])
    VALUES ('initial', 1, 1000, GETUTCDATE())
END
GO

PRINT 'TokenRange schema and table created successfully!'

