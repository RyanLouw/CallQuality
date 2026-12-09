using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0007)]
public class _0007_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {
        Execute.Script(@"Migrations\Scripts\0007.sql");
    }
}
