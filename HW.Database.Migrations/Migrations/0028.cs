using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0028)]
public class _0028_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {
        Execute.Script(@"Migrations\Scripts\0028.sql");
    }
}
