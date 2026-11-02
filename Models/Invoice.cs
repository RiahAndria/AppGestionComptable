namespace Stage.Models;

public sealed record Invoice(
    string Number,
    string Date,
    string Client,
    string Amount,
    string Status);
