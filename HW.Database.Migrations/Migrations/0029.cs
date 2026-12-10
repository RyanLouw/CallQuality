using FluentMigrator;

namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0029)]
public class _0029_Schema : Migration
{
    public override void Up()
    {
        Execute.Script(@"Migrations\Scripts\0029.sql");
    }

    public override void Down()
    {
        Execute.Sql("DROP PROCEDURE IF EXISTS dbo.GetHourlyKpiCounts;");
    }
}
