namespace Stage.Models;

public sealed record Payment(
    string Reference,
    string Date,
    string Client,
    string InvoiceNumber,
    string Method,
    string Amount);
