namespace Stage.Models;

public sealed record Invoice(
    string Number,
    string Date,
    string DueDate,
    string Client,
    string Subject,
    string Type,
    string Amount,
    string Status);
