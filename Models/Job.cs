namespace ProjectJob.Models;

public sealed record Job(
    string Id,
    string Title,
    string Employer,
    string[] Tags,
    string Description
);