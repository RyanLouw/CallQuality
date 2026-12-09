using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0019)]
public class _0019_Schema : Migration
{
    public override void Down()
    {
        Execute.Sql(@"
        DELETE FROM dbo.AssessmentTypes
        WHERE AssessmentTypeId = 6;

        DECLARE @MaxAssessmentTypeId INT =
            ISNULL((SELECT MAX(AssessmentTypeId) FROM dbo.AssessmentTypes), 0);

        DBCC CHECKIDENT ('dbo.AssessmentTypes', RESEED, @MaxAssessmentTypeId);
    ");
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0019_assessemntTypes.sql");
    }
}
