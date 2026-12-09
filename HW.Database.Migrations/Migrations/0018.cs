using FluentMigrator;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0018)]
public class _0018_Schema : Migration
{
    public override void Down()
    {
        Execute.Script(@"Migrations\Scripts\0015.sql");
    }


    public override void Up()
    {

        Execute.Script(@"Migrations\Scripts\0018.sql");
    }
}
