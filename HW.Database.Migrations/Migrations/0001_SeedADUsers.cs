using FluentMigrator;
using System.IO.Compression;


namespace HW.Database.Migrations;

[Tags(TagNames.ADUsers)]
[Migration(0001)]
public class _0001_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {
        if (Schema.Schema("dbo").Table("ADUser").Exists())
        {
            return;
        }

        string zipPath = @".\Migrations\Scripts\0001_SeedADUsers.zip";
        string extractDir = @".\Migrations\0001\Extracted";

        Directory.CreateDirectory(extractDir);

        ZipFile.ExtractToDirectory(zipPath, extractDir, overwriteFiles: true);
        string path = Path.Combine(extractDir, "0001_SeedADUsers.sql");
        Execute.Script(path);

    }
}





