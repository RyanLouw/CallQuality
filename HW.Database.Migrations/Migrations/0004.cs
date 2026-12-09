using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0004)]
public class _0004_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {
        Execute.Script(@"Migrations\Scripts\0004.sql");
    }
}
