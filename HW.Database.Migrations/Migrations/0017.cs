using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0017)]
public class _0017_Schema : Migration
{
    public override void Down()
    {
        Execute.Sql($"DROP PROCEDURE IF EXISTS dbo.GetManagerHomeOverview");
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0017.sql");
    }
}
