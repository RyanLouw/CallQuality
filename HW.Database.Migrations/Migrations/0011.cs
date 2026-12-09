using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0011)]
public class _0011_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0011.sql");
    }
}
