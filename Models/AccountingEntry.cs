namespace Stage.Models;

public sealed record AccountingEntry(
    string Date,
    string Reference,
    string DebitAccount,
    string CreditAccount,
    string Description,
    string Amount);
