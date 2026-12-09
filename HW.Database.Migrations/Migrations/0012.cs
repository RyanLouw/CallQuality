using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0012)]
public class _0012_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0012.sql");
    }
}
