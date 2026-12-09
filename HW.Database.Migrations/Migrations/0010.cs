using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0010)]
public class _0010_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0010.sql");
    }
}
