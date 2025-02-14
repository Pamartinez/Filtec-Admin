IF EXISTS (SELECT 1 FROM sysobjects WHERE name = 'pr_Products_Formula')
BEGIN

	Print 'Droping Procedure pr_Products_Formula'
	DROP FUNCTION [dbo].[pr_Products_Formula]

END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


Print 'Creating Procedure pr_Products_Formula'
GO


/***** PLEASE EDIT FROM VISUAL STUDIO *****/

Create Procedure dbo.pr_Products_Formula
(
	@Id 
)
As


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
END CATCH;

SELECT @Result AS Result;


GO
PRINT 'Granting Permission to pr_Products_Formula'
GO
