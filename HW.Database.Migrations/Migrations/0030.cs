using FluentMigrator;

namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0030)]
public class _0030_Schema : Migration
{
    public override void Up()
    {
        Execute.Script(@"Migrations\Scripts\0030.sql");
    }

    public override void Down()
    {
        Execute.Script(@"Migrations\Scripts\0029.sql");
    }
}
