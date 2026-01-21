using Dapper;
using Genocs.DapperDemo.Domain.Models;
using System.Data;

namespace Genocs.DapperDemo.Domain.Data.Maps;

/// <summary>
/// Custom Dapper type handler for Invoice mapping
/// </summary>
public class InvoiceMap : SqlMapper.TypeHandler<Invoice>
{
    /// <summary>
    /// Parses a database value into an Invoice object
    /// </summary>
    public override Invoice Parse(object value)
    {
        if (value == null || value == DBNull.Value)
        {
            return new Invoice();
        }

        // If the value is already an Invoice, return it
        if (value is Invoice invoice)
        {
            return invoice;
        }

        throw new DataException($"Cannot convert {value.GetType()} to Invoice");
    }

    /// <summary>
    /// Sets a parameter value for database operations
    /// </summary>
    public override void SetValue(IDbDataParameter parameter, Invoice? value)
    {
        if (value == null)
        {
            parameter.Value = DBNull.Value;
        }
        else
        {
            parameter.Value = value;
        }
    }
}
