using System;
using System.Collections.Generic;
using System.Linq;
using ProjectJob.Models;

namespace ProjectJob.Services;

public sealed class SavedJobsService
{
    // Simple in-memory singleton so no DI changes are required.
    public static SavedJobsService Instance { get; } = new SavedJobsService();

    private readonly List<Job> _saved = new();

    private SavedJobsService() { }

    public IReadOnlyList<Job> GetAll() => _saved.AsReadOnly();

    public event Action? SavedJobsChanged;

    public void Save(Job job)
    {
        if (_saved.Any(j => j.Id == job.Id))
            return;

        _saved.Add(job);
        SavedJobsChanged?.Invoke();
    }

    public void Remove(string id)
    {
        var j = _saved.FirstOrDefault(x => x.Id == id);
        if (j is null) return;

        _saved.Remove(j);
        SavedJobsChanged?.Invoke();
    }

    public bool IsSaved(string id) => _saved.Any(j => j.Id == id);
}