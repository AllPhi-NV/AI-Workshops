namespace AllPhi.ProjectManager.UnitTests;

/// <summary>
/// Helper class for async enumeration in unit tests.
/// </summary>
/// <typeparam name="T">The type of objects to enumerate.</typeparam>
internal class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
{
    private readonly IEnumerator<T> _enumerator;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestAsyncEnumerator{T}"/> class.
    /// </summary>
    /// <param name="enumerator">The synchronous enumerator to wrap.</param>
    public TestAsyncEnumerator(IEnumerator<T> enumerator)
    {
        _enumerator = enumerator;
    }

    /// <summary>
    /// Gets the current element in the collection.
    /// </summary>
    public T Current => _enumerator.Current;

    /// <summary>
    /// Advances the enumerator to the next element of the collection.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask<bool> MoveNextAsync() => new(_enumerator.MoveNext());

    /// <summary>
    /// Disposes the enumerator.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public ValueTask DisposeAsync()
    {
        _enumerator.Dispose();
        return new ValueTask();
    }
}
