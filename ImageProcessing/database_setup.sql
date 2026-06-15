IF DB_ID('ImageProcessingDb') IS NULL
BEGIN
    CREATE DATABASE ImageProcessingDb;
END
GO

USE ImageProcessingDb;
GO

IF OBJECT_ID('ProcessingRuns', 'U') IS NULL
BEGIN
    CREATE TABLE ProcessingRuns
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        OperationName NVARCHAR(100) NOT NULL,
        ImageCount INT NOT NULL,
        DurationMs BIGINT NOT NULL,
        AllocatedMemoryMb FLOAT NOT NULL,
        WorkingSetMemoryMb FLOAT NOT NULL,
        IsOptimized BIT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

IF OBJECT_ID('ProcessingImages', 'U') IS NULL
BEGIN
    CREATE TABLE ProcessingImages
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        RunId INT NOT NULL,
        InputPath NVARCHAR(500) NOT NULL,
        OutputPath NVARCHAR(500) NULL,
        Status NVARCHAR(50) NOT NULL,
        ErrorMessage NVARCHAR(MAX) NULL,

        CONSTRAINT FK_ProcessingImages_ProcessingRuns
            FOREIGN KEY (RunId) REFERENCES ProcessingRuns(Id)
    );
END
GO