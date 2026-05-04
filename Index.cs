public enum InvoiceStatus
{
    Draft,
    Finalized,
    Paid
}

public enum BillingType
{
    FlatRate,
    UsageBased,
    Tiered
}
public class Invoice
{
    public string Id { get; set; }
    public InvoiceStatus Status { get; set; }
    public BillingType BillingType { get; set; }
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
}
public class InvoiceService
{
    public void CreateInvoice(Invoice invoice)
    {
        // Logic to create an invoice
    }

    public void UpdateInvoice(Invoice invoice)
    {
        // Logic to update an invoice
    }

    public void DeleteInvoice(string invoiceId)
    {
        // Logic to delete an invoice
    }

    public Invoice GetInvoice(string invoiceId)
    {
        // Logic to retrieve an invoice
        return new Invoice();
    }
}
