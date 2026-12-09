using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0021)]
public class _0021_Schema : Migration
{
    public override void Down()
    {
        Delete.Table("RequiredTrainingEmailAlert").InSchema("dbo");
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0021_AddRequiredTrainingEmailAlert.sql");
    }
}
