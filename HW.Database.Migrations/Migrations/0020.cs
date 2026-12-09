using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0020)]
public class _0020_Schema : Migration
{
    public override void Down()
    {
        Delete.Table("AssessmentTrainingLink").InSchema("dbo");
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0020_AddAssessmentTrainingLink.sql");
    }
}
