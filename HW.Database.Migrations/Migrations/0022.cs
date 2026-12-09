using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0022)]
public class _0022_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {
        Execute.Script(@"Migrations\Scripts\0022.sql");
    }
}
