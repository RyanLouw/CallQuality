namespace CallQuality.Core.Manager.AssessmentsManager.Models;

public static class RubixPharmacy
{
    public static string? Resolve(string? pharmacyGroup, string? systemName, string? assessmentType)
    {
        return ReadSite(pharmacyGroup) ?? ReadSite(systemName) ?? ReadSite(assessmentType) ??
            (string.Equals(assessmentType?.Trim(), "PRP", StringComparison.OrdinalIgnoreCase) ? "IND" : null);
    }

    private static string? ReadSite(string? value)
    {
        var name = value?.Trim().Replace("-", "").ToUpperInvariant();
        if (name is "DC" or "DISCHEM" || name?.StartsWith("DISCHEM ", StringComparison.Ordinal) == true)
        {
            return "DC";
        }

        if (name is "IND" or "INDEPENDENT" || name?.StartsWith("INDEPENDENT ", StringComparison.Ordinal) == true)
        {
            return "IND";
        }

        return null;
    }
}
