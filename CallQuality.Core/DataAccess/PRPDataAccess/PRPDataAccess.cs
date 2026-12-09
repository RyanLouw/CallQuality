using CallQuality.Core.DataAccess.Context;
using CallQuality.Core.DataAccess.Context.Entities.StoredProcedureResults.Interactions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CallQuality.Core.DataAccess.PRPDataAccess;


public class PRPDataAccess : IPRPDataAccess
{
    private readonly PRPDbContext _context;
    private readonly string _schema;
    public PRPDataAccess(PRPDbContext context, IConfiguration configuration)
    {
        _context = context; var schema = configuration["StoredProcedureSchemas:PRP"];
        if (string.IsNullOrWhiteSpace(schema))
        {
            throw new InvalidOperationException("The PRP stored procedure schema is not configured.");
        }

        _schema = $"[{schema.Replace("]", "]]", StringComparison.Ordinal)}]";
    }
    public async Task<List<InteractionResult>> GetPRPFullInteractionsAsync(DateTime specifiedDate, string extension)
    {
        var sql = $"EXEC {_schema}.GetPRPFullInteraction @SpecifiedDate, @Extension";

        var dateParam = new SqlParameter("@SpecifiedDate", specifiedDate);
        var extParam = new SqlParameter("@Extension", extension ?? (object)DBNull.Value);

        return await _context.Database
            .SqlQueryRaw<InteractionResult>(sql, dateParam, extParam)
            .ToListAsync();
    }
}
