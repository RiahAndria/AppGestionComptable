namespace Stage.Models;

public sealed record LedgerMovement(
    string Date,
    string Reference,
    string Description,
    string Debit,
    string Credit,
    string Balance);
