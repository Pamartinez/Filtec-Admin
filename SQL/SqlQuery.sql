CREATE TABLE Materials (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    UnitSymbol VARCHAR(10) NOT NULL,
    UnitOf VARCHAR(10) NOT NULL,
    Amount DECIMAL(18) NOT NULL,
    Price DECIMAL(18) NOT NULL,
    CreateDateTime DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

CREATE TABLE Formulas (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    Round INT NOT NULL,
    Revenue INT NOT NULL,
    IsProfitPercentage BIT  NOT NULL,
    UnitSymbol VARCHAR(10) NOT NULL,
    UnitOf VARCHAR(10) NOT NULL,
    Amount DECIMAL(18) NOT NULL,
    CreateDateTime DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdateDateTime DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);



CREATE TABLE SearchTags (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    TagName NVARCHAR(255) NOT NULL
);


CREATE TABLE Formula_Materials(
    MaterialId UNIQUEIDENTIFIER NOT NULL,
    FormulaId UNIQUEIDENTIFIER NOT NULL,
    UnitSymbol NVARCHAR(50) NOT NULL,
    Amount DECIMAL(18, 2) NOT NULL,
    Round INT,
    FOREIGN KEY (FormulaId) REFERENCES Formulas(Id),
    FOREIGN KEY (MaterialId) REFERENCES Materials(Id) 
);


CREATE TABLE Formula_Discounts (
    FormulaId UNIQUEIDENTIFIER NOT NULL,
    FromAmount INT,
    ToAmount INT,
    Discount INT,
    FOREIGN KEY (FormulaId) REFERENCES Formulas(Id)
);


CREATE TABLE Formula_SearchTags (
    FormulaId UNIQUEIDENTIFIER NOT NULL,
    SearchTagId UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY (FormulaId, SearchTagId),
    FOREIGN KEY (FormulaId) REFERENCES Formulas(Id),
    FOREIGN KEY (SearchTagId) REFERENCES SearchTags(Id)
);


DECLARE @Result INT;
BEGIN TRANSACTION;

BEGIN TRY
    DELETE FROM Formula_SearchTags WHERE FormulaId = @Id;
    DELETE FROM Formula_Discounts WHERE FormulaId = @Id;
    DELETE FROM Formula_Materials WHERE FormulaId = @Id;
    DELETE FROM Formula WHERE Id = @Id;

    COMMIT TRANSACTION; 
    SET @Result = 1; -- Success
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION; 
    SET @Result = 0; -- Failure

    -- Optionally, log the error
    PRINT ERROR_MESSAGE();
END CATCH;

SELECT @Result AS Result;

