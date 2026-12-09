using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0015)]
public class _0015_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0015.sql");
    }
}
