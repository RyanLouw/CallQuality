using CallQuality.Core.DataAccess.Context;
using CallQuality.Core.DataAccess.Context.Entities.StoredProcedureResults.Interactions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CallQuality.Core.DataAccess.DischemSRSDataAccess;

public class DischemSRSDataAccess: IDischemSRSDataAccess
{

    private readonly DischemSRSDbContext _context;
    private readonly string _schema;
    public DischemSRSDataAccess(DischemSRSDbContext context, IConfiguration configuration)
    {
        _context = context;
        var schema = configuration["StoredProcedureSchemas:DischemSRS"];
        if (string.IsNullOrWhiteSpace(schema))
        {
            throw new InvalidOperationException("The DischemSRS stored procedure schema is not configured.");
        }

        _schema = $"[{schema.Replace("]", "]]", StringComparison.Ordinal)}]";
    }

    public async Task<List<InteractionResult>> GetDischemSRSFullInteractionsAsync(DateTime specifiedDate, string extension)
    {

        var sql = $"EXEC {_schema}.[GetDischemSRSFullInteraction] @SpecifiedDate, @Extension";

        var dateParam = new SqlParameter("@SpecifiedDate", specifiedDate);
        var extParam = new SqlParameter("@Extension", extension ?? (object)DBNull.Value);

        return await _context.Database
            .SqlQueryRaw<InteractionResult>(sql, dateParam, extParam)
            .ToListAsync();
    }



}
