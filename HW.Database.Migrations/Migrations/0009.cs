using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0009)]
public class _0009_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0009.sql");
    }
}
