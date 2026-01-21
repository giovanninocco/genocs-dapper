using Dapper;
using Genocs.DapperDemo.Domain.Models;
using System.Data;

namespace Genocs.DapperDemo.Domain.Data.Maps;

/// <summary>
/// Custom Dapper type handler for InvoiceItem mapping
/// </summary>
public class InvoiceItemMap : SqlMapper.TypeHandler<InvoiceItem>
{
    /// <summary>
    /// Parses a database value into an InvoiceItem object
    /// </summary>
    public override InvoiceItem Parse(object value)
    {
        if (value == null || value == DBNull.Value)
        {
            return new InvoiceItem();
        }

        // If the value is already an InvoiceItem, return it
        if (value is InvoiceItem invoiceItem)
        {
            return invoiceItem;
        }

        throw new DataException($"Cannot convert {value.GetType()} to InvoiceItem");
    }

    /// <summary>
    /// Sets a parameter value for database operations
    /// </summary>
    public override void SetValue(IDbDataParameter parameter, InvoiceItem? value)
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
