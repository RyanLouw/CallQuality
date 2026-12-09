using FluentMigrator;
using System.IO.Compression;


namespace HW.Database.Migrations;

[Tags(TagNames.CallQuality)]
[Migration(0002)]
public class _0002_Schema : Migration
{
    public override void Down()
    {
    }


    public override void Up()
    {
        if (Schema.Schema("dbo").Table("Assessments").Exists())
        {
            return;
        }


        string zipPath = @".\Migrations\Scripts\0002_CallQualityCreate.zip";
        string extractDir = @".\Migrations\0002\Extracted";

        Directory.CreateDirectory(extractDir);

        ZipFile.ExtractToDirectory(zipPath, extractDir, overwriteFiles: true);
        string path = Path.Combine(extractDir, "0002_CallQualityCreate.sql");
        Execute.Script(path);



        string zipPath2 = @".\Migrations\Scripts\0003_SeedDate.zip";
        string extractDir2 = @".\Migrations\0003\Extracted";

        Directory.CreateDirectory(extractDir2);

        ZipFile.ExtractToDirectory(zipPath2, extractDir2, overwriteFiles: true);
        string path2 = Path.Combine(extractDir2, "0003_SeedDate.sql");
        Execute.Script(path2);

    }
}
