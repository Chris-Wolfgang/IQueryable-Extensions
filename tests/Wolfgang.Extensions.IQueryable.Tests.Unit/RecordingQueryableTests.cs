using System;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;

namespace Wolfgang.Extensions.IQueryable.Tests.Unit;

public class RecordingQueryableTests
{
    [Fact]
    public void ElementType_is_the_element_type()
    {
        Assert.Equal(typeof(int), new RecordingQueryable<int>().ElementType);
    }



    [Fact]
    public void Expression_of_a_new_query_is_a_constant_of_itself()
    {
        var query = new RecordingQueryable<int>();

        Assert.Same(query, ((ConstantExpression)query.Expression).Value);
    }



    [Fact]
    public void GetEnumerator_throws_NotSupportedException()
    {
        var query = new RecordingQueryable<int>();

        Assert.Throws<NotSupportedException>(() => query.GetEnumerator());
        Assert.Throws<NotSupportedException>(() => ((IEnumerable)query).GetEnumerator());
    }



    [Fact]
    public void CreateQuery_non_generic_throws_NotSupportedException()
    {
        var query = new RecordingQueryable<int>();

        Assert.Throws<NotSupportedException>(() => query.Provider.CreateQuery(query.Expression));
    }



    [Fact]
    public void Execute_throws_NotSupportedException()
    {
        var query = new RecordingQueryable<int>();

        Assert.Throws<NotSupportedException>(() => query.Provider.Execute(query.Expression));
        Assert.Throws<NotSupportedException>(() => query.Provider.Execute<int>(query.Expression));
    }
}
