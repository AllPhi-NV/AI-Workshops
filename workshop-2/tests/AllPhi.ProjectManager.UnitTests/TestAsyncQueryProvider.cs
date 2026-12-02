using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace AllPhi.ProjectManager.UnitTests;

/// <summary>
/// Helper class for creating async query providers for mocking EF Core DbSets.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
internal class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
{
    private readonly IQueryProvider _inner;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestAsyncQueryProvider{TEntity}"/> class.
    /// </summary>
    /// <param name="inner">The inner query provider.</param>
    internal TestAsyncQueryProvider(IQueryProvider inner)
    {
        _inner = inner;
    }

    /// <summary>
    /// Creates the query.
    /// </summary>
    public IQueryable CreateQuery(Expression expression)
    {
        return new TestAsyncEnumerable<TEntity>(expression);
    }

    /// <summary>
    /// Creates the query.
    /// </summary>
    public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
    {
        return new TestAsyncEnumerable<TElement>(expression);
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    public object? Execute(Expression expression)
    {
        return _inner.Execute(expression);
    }

    /// <summary>
    /// Executes the query.
    /// </summary>
    public TResult Execute<TResult>(Expression expression)
    {
        return _inner.Execute<TResult>(expression);
    }

    /// <summary>
    /// Executes the query asynchronously.
    /// </summary>
    public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
    {
        var resultType = typeof(TResult).GetGenericArguments()[0];
        var executeMethod = typeof(IQueryProvider)
            .GetMethod(nameof(IQueryProvider.Execute), 1, new[] { typeof(Expression) })!
            .MakeGenericMethod(resultType);

        var result = executeMethod.Invoke(_inner, new object[] { expression });
        
        // Wrap the result in Task.FromResult and cast to TResult
        var taskFromResultMethod = typeof(Task)
            .GetMethod(nameof(Task.FromResult))!
            .MakeGenericMethod(resultType);
        
        return (TResult)taskFromResultMethod.Invoke(null, new[] { result })!;
    }
}

/// <summary>
/// Helper class for creating async enumerable collections for mocking EF Core DbSets.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
internal class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TestAsyncEnumerable{T}"/> class.
    /// </summary>
    /// <param name="enumerable">The enumerable collection.</param>
    public TestAsyncEnumerable(IEnumerable<T> enumerable)
        : base(enumerable)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TestAsyncEnumerable{T}"/> class.
    /// </summary>
    /// <param name="expression">The expression.</param>
    public TestAsyncEnumerable(Expression expression)
        : base(expression)
    { }

    /// <summary>
    /// Gets the async enumerator.
    /// </summary>
    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
    {
        return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
    }

    IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
}
