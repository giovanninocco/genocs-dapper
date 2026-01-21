-- =============================================
-- Invoice System Database Script
-- Created: January 21, 2026
-- Description: Creates tables for invoice management system
-- =============================================

-- Create Invoices Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Invoices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Invoices] (
        [Id] INT PRIMARY KEY IDENTITY(1,1),
        [CustomerId] INT NOT NULL,
        [CustomerName] NVARCHAR(255) NOT NULL,
        [InvoiceDate] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        [DueDate] DATETIME NOT NULL,
        [SubTotal] DECIMAL(18, 2) NOT NULL DEFAULT 0,
        [TaxAmount] DECIMAL(18, 2) NOT NULL DEFAULT 0,
        [TotalAmount] DECIMAL(18, 2) NOT NULL DEFAULT 0,
        [Status] NVARCHAR(50) NOT NULL DEFAULT 'Draft', -- Draft, Issued, Paid, Overdue
        [Description] NVARCHAR(MAX) NULL,
        [CreatedAt] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME NOT NULL DEFAULT GETUTCDATE()
    );

    -- Create index on CustomerId for faster lookups
    CREATE INDEX [IX_Invoices_CustomerId] ON [dbo].[Invoices] ([CustomerId]);
    
    -- Create index on Status for filtering
    CREATE INDEX [IX_Invoices_Status] ON [dbo].[Invoices] ([Status]);
    
    -- Create index on InvoiceDate for sorting
    CREATE INDEX [IX_Invoices_InvoiceDate] ON [dbo].[Invoices] ([InvoiceDate]);
END

-- Create InvoiceItems Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[InvoiceItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[InvoiceItems] (
        [Id] INT PRIMARY KEY IDENTITY(1,1),
        [InvoiceId] INT NOT NULL,
        [Description] NVARCHAR(MAX) NOT NULL,
        [Quantity] INT NOT NULL DEFAULT 1,
        [UnitPrice] DECIMAL(18, 2) NOT NULL DEFAULT 0,
        [TotalPrice] DECIMAL(18, 2) NOT NULL DEFAULT 0,
        [CreatedAt] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_InvoiceItems_Invoices] FOREIGN KEY ([InvoiceId]) 
            REFERENCES [dbo].[Invoices]([Id]) ON DELETE CASCADE
    );

    -- Create index on InvoiceId for foreign key lookups
    CREATE INDEX [IX_InvoiceItems_InvoiceId] ON [dbo].[InvoiceItems] ([InvoiceId]);
END

-- =============================================
-- Sample Data for Testing
-- =============================================

-- Insert sample invoices
IF NOT EXISTS (SELECT * FROM [dbo].[Invoices])
BEGIN
    INSERT INTO [dbo].[Invoices] 
        ([CustomerId], [CustomerName], [InvoiceDate], [DueDate], [SubTotal], [TaxAmount], [TotalAmount], [Status], [Description])
    VALUES
        (1, 'Acme Corporation', '2026-01-10', '2026-02-10', 1000.00, 100.00, 1100.00, 'Issued', 'Monthly subscription'),
        (2, 'TechStart Inc', '2026-01-15', '2026-02-15', 2500.00, 250.00, 2750.00, 'Paid', 'Consulting services'),
        (3, 'Global Solutions Ltd', '2026-01-20', '2026-02-20', 1500.00, 150.00, 1650.00, 'Draft', 'Software licensing');
    
    -- Insert sample invoice items
    INSERT INTO [dbo].[InvoiceItems]
        ([InvoiceId], [Description], [Quantity], [UnitPrice], [TotalPrice])
    VALUES
        (1, 'Monthly License Fee', 1, 1000.00, 1000.00),
        (2, 'Consulting - Senior Developer (40 hrs)', 40, 50.00, 2000.00),
        (2, 'Consulting - Architect (10 hrs)', 10, 50.00, 500.00),
        (3, 'Enterprise Software License', 1, 1500.00, 1500.00);
END

-- =============================================
-- Views for common queries
-- =============================================

-- Invoice Summary View
IF OBJECT_ID('[dbo].[vw_InvoiceSummary]', 'V') IS NOT NULL
    DROP VIEW [dbo].[vw_InvoiceSummary];
GO

CREATE VIEW [dbo].[vw_InvoiceSummary] AS
SELECT 
    i.[Id],
    i.[CustomerName],
    i.[InvoiceDate],
    i.[DueDate],
    i.[TotalAmount],
    i.[Status],
    COUNT(ii.[Id]) AS [ItemCount]
FROM [dbo].[Invoices] i
LEFT JOIN [dbo].[InvoiceItems] ii ON i.[Id] = ii.[InvoiceId]
GROUP BY i.[Id], i.[CustomerName], i.[InvoiceDate], i.[DueDate], i.[TotalAmount], i.[Status];
GO

-- Revenue Summary View
IF OBJECT_ID('[dbo].[vw_RevenueSummary]', 'V') IS NOT NULL
    DROP VIEW [dbo].[vw_RevenueSummary];
GO

CREATE VIEW [dbo].[vw_RevenueSummary] AS
SELECT 
    SUM(CASE WHEN [Status] = 'Paid' THEN [TotalAmount] ELSE 0 END) AS [PaidRevenue],
    SUM(CASE WHEN [Status] = 'Issued' THEN [TotalAmount] ELSE 0 END) AS [IssuedRevenue],
    SUM(CASE WHEN [Status] = 'Overdue' THEN [TotalAmount] ELSE 0 END) AS [OverdueRevenue],
    SUM([TotalAmount]) AS [TotalRevenue],
    COUNT(*) AS [TotalInvoices]
FROM [dbo].[Invoices];
GO
