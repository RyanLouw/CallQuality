using CallQuality.Core.DataAccess.Context;
using CallQuality.Core.DataAccess.Context.Entities.StoredProcedureResults.Interactions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CallQuality.Core.DataAccess.DischemPRPDataAccess;

public class DischemPRPDataAccess : IDischemPRPDataAccess
{
    private readonly DischemPRPDbContext _context;
    private readonly string _schema;

    public DischemPRPDataAccess(DischemPRPDbContext context, IConfiguration configuration)
    {
        _context = context;         
        var schema = configuration["StoredProcedureSchemas:DischemPRP"];
        if (string.IsNullOrWhiteSpace(schema))
        {
            throw new InvalidOperationException("The DischemPRP stored procedure schema is not configured.");
        }

        _schema = $"[{schema.Replace("]", "]]", StringComparison.Ordinal)}]";
    }

    public async Task<List<InteractionResult>> GetDischemPRPFullInteractionsAsync(DateTime specifiedDate, string extension)
    {
        var sql = $"EXEC {_schema}.[GetDischemPRPFullInteraction] @SpecifiedDate, @Extension";

        var dateParam = new SqlParameter("@SpecifiedDate", specifiedDate);
        var extParam = new SqlParameter("@Extension", extension ?? (object)DBNull.Value);

        return await _context.Database
            .SqlQueryRaw<InteractionResult>(sql, dateParam, extParam)
            .ToListAsync();

    }
}
