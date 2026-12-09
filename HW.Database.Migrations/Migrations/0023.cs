using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0023)]
public class _0023_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {
        Execute.Script(@"Migrations\Scripts\0023.sql");
    }
}
