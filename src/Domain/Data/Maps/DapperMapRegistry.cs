using Dapper;

namespace Genocs.DapperDemo.Domain.Data.Maps;

/// <summary>
/// Dapper custom map registry for managing type handlers
/// </summary>
public static class DapperMapRegistry
{
    private static bool _isRegistered = false;

    /// <summary>
    /// Registers all custom Dapper type handlers for the invoice system
    /// </summary>
    public static void RegisterMaps()
    {
        if (_isRegistered)
        {
            return;
        }

        try
        {
            // Register Invoice type handler
            SqlMapper.AddTypeHandler(new InvoiceMap());

            // Register InvoiceItem type handler
            SqlMapper.AddTypeHandler(new InvoiceItemMap());

            _isRegistered = true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to register Dapper custom type handlers", ex);
        }
    }

    /// <summary>
    /// Clears all registered type handlers (useful for testing)
    /// </summary>
    public static void ClearMaps()
    {
        _isRegistered = false;
    }
}
