using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Wolfgang.Extensions.IQueryable.Tests.Unit;

/// <summary>
/// An <see cref="IQueryable{T}"/> whose provider only records the expression it is given and
/// never runs it. Unlike <see cref="Queryable.AsQueryable{TElement}(IEnumerable{TElement})"/>
/// it needs no dynamic code, so the tests that inspect the predicate a method builds also run
/// in the Native AOT suite.
/// </summary>
internal sealed class RecordingQueryable<T> : IQueryable<T>, IQueryProvider
{
    public RecordingQueryable()
    {
        Expression = Expression.Constant(this);
    }



    private RecordingQueryable(Expression expression)
    {
        Expression = expression;
    }



    public Type ElementType => typeof(T);



    public Expression Expression { get; }



    public IQueryProvider Provider => this;



    public IEnumerator<T> GetEnumerator() => throw new NotSupportedException("RecordingQueryable only records expressions.");



    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();



    public System.Linq.IQueryable CreateQuery(Expression expression) => throw new NotSupportedException("Use the generic CreateQuery.");



    public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new RecordingQueryable<TElement>(expression);



    public object Execute(Expression expression) => throw new NotSupportedException("RecordingQueryable only records expressions.");



    public TResult Execute<TResult>(Expression expression) => throw new NotSupportedException("RecordingQueryable only records expressions.");
}
