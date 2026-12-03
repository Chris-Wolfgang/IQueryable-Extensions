#if NET8_0_OR_GREATER
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Wolfgang.Extensions.IQueryable.Tests.Unit;

/// <summary>
/// Runs <c>WhereInRangeExcludeBoth</c> and
/// <c>WhereInRangeIncludeBoth</c> through a real
/// EF Core provider (SQLite, in memory). EF Core throws when a <c>Where</c> predicate
/// cannot be translated, so a query that returns rows was evaluated in SQL, and
/// <c>ToQueryString</c> shows the comparison and the parameterized bounds.
/// </summary>
public sealed class QueryableRangeEfCoreTranslationTests
{
    [Fact]
    public async Task WhereInRangeExcludeBoth_when_key_is_int_is_evaluated_by_the_database()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRangeExcludeBoth(p => p.Quantity, 10, 100)
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "stapler" }, names);
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_is_int_is_evaluated_by_the_database()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRangeIncludeBoth(p => p.Quantity, 10, 100)
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "lamp", "ruler", "stapler" }, names);
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_is_DateTime_is_evaluated_by_the_database()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRangeIncludeBoth(p => p.Added, new DateTime(2026, 4, 1), new DateTime(2026, 6, 30))
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "lamp", "pencil", "ruler" }, names);
    }



    [Fact]
    public async Task WhereInRangeExcludeBoth_when_key_is_string_is_evaluated_by_the_database()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRangeExcludeBoth(p => p.Name, "d", "r")
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "lamp", "pencil" }, names);
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_is_string_is_evaluated_by_the_database()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRangeIncludeBoth(p => p.Name, "lamp", "ruler")
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "lamp", "pencil", "ruler" }, names);
    }



    [Fact]
    public async Task WhereInRangeExcludeBoth_when_key_has_operators_translates_to_parameterized_comparisons()
    {
        await using var context = await CreateSeededContextAsync();

        var sql = context.Products
            .WhereInRangeExcludeBoth(p => p.Quantity, 10, 100)
            .ToQueryString();

        Assert.Matches
        (
            @"WHERE ""p""\.""Quantity"" > @\w+ AND ""p""\.""Quantity"" < @\w+",
            sql
        );
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_has_operators_translates_to_inclusive_comparisons()
    {
        await using var context = await CreateSeededContextAsync();

        var sql = context.Products
            .WhereInRangeIncludeBoth(p => p.Quantity, 10, 100)
            .ToQueryString();

        Assert.Matches
        (
            @"WHERE ""p""\.""Quantity"" >= @\w+ AND ""p""\.""Quantity"" <= @\w+",
            sql
        );
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_translated_names_the_parameters_after_the_bounds()
    {
        // @__lowerBound_0 / @__upperBound_1 up to EF Core 9, @lowerBound / @upperBound from EF Core 10.
        await using var context = await CreateSeededContextAsync();

        var sql = context.Products
            .WhereInRangeIncludeBoth(p => p.Quantity, 10, 100)
            .ToQueryString();

        Assert.Matches
        (
            @"WHERE ""p""\.""Quantity"" >= @(__)?lowerBound\w* AND ""p""\.""Quantity"" <= @(__)?upperBound\w*",
            sql
        );
    }



    [Fact]
    public async Task WhereInRangeExcludeBoth_when_key_is_string_translates_to_parameterized_comparisons()
    {
        await using var context = await CreateSeededContextAsync();

        var sql = context.Products
            .WhereInRangeExcludeBoth(p => p.Name, "d", "r")
            .ToQueryString();

        Assert.Matches
        (
            @"WHERE ""p""\.""Name"" > @\w+ AND ""p""\.""Name"" < @\w+",
            sql
        );
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_is_nullable_is_evaluated_by_the_database_and_skips_nulls()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRangeIncludeBoth(p => p.Rating, 2, 4)
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "lamp", "ruler" }, names);
    }



    [Fact]
    public async Task WhereInRangeExcludeBoth_when_key_is_nullable_translates_to_parameterized_comparisons()
    {
        await using var context = await CreateSeededContextAsync();

        var sql = context.Products
            .WhereInRangeExcludeBoth(p => p.Rating, 1, 5)
            .ToQueryString();

        Assert.Matches
        (
            @"WHERE ""p""\.""Rating"" > @\w+ AND ""p""\.""Rating"" < @\w+",
            sql
        );
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_is_a_nullable_string_column_skips_nulls()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRangeIncludeBoth(p => p.Code, "a", "c")
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "lamp" }, names);
    }



    [Fact]
    public async Task WhereInRangeExcludeBoth_when_key_is_a_nullable_string_column_translates_the_null_check()
    {
        await using var context = await CreateSeededContextAsync();

        var sql = context.Products
            .WhereInRangeExcludeBoth(p => p.Code, "a", "c")
            .ToQueryString();

        Assert.Matches
        (
            @"WHERE ""p""\.""Code"" IS NOT NULL AND ""p""\.""Code"" > @\w+ AND ""p""\.""Code"" < @\w+",
            sql
        );
    }



    [Fact]
    public async Task WhereInRange_when_bounds_is_ExcludeUpper_translates_to_a_half_open_comparison()
    {
        await using var context = await CreateSeededContextAsync();

        var sql = context.Products
            .WhereInRange(p => p.Quantity, 10, 100, RangeBounds.ExcludeUpper)
            .ToQueryString();

        Assert.Matches
        (
            @"WHERE ""p""\.""Quantity"" >= @\w+ AND ""p""\.""Quantity"" < @\w+",
            sql
        );
    }



    [Fact]
    public async Task WhereInRange_when_bounds_is_ExcludeLower_is_evaluated_by_the_database()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRange(p => p.Quantity, 10, 100, RangeBounds.ExcludeLower)
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "lamp", "stapler" }, names);
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_is_Guid_translates_to_parameterized_comparisons()
    {
        // Guid has comparison operators from .NET 7, so every slot this file compiles for uses them.
        await using var context = await CreateSeededContextAsync();

        var sql = context.Products
            .WhereInRangeIncludeBoth(p => p.Token, Guid.Empty, new Guid(3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0))
            .ToQueryString();

        Assert.Matches
        (
            @"WHERE ""p""\.""Token"" >= @\w+ AND ""p""\.""Token"" <= @\w+",
            sql
        );
    }



    [Fact]
    public async Task WhereInRangeExcludeBoth_when_key_is_DateOnly_is_evaluated_by_the_database()
    {
        await using var context = await CreateSeededContextAsync();

        var names = await context.Products
            .WhereInRangeExcludeBoth(p => p.Day, new DateOnly(2026, 1, 1), new DateOnly(2026, 4, 1))
            .OrderBy(p => p.Id)
            .Select(p => p.Name)
            .ToArrayAsync();

        Assert.Equal(new[] { "lamp", "pencil" }, names);
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_is_DateTimeOffset_is_not_translated_by_SQLite()
    {
        // The comparison is a plain >= / <=; it is the SQLite provider that has no translation
        // for DateTimeOffset. EF Core throws instead of silently evaluating on the client.
        await using var context = await CreateSeededContextAsync();

        var query = context.Products.WhereInRangeIncludeBoth
        (
            p => p.Stamp,
            new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero)
        );

        Assert.Throws<InvalidOperationException>(() => query.ToQueryString());
    }



    [Fact]
    public async Task WhereInRangeIncludeBoth_when_key_compares_through_the_interface_is_not_translated()
    {
        // bool implements IComparable<bool> but has no comparison operators, so the predicate
        // calls IComparable<bool>.CompareTo behind a Convert. EF Core does not translate that,
        // and it throws instead of silently evaluating on the client.
        await using var context = await CreateSeededContextAsync();

        var query = context.Products.WhereInRangeIncludeBoth(p => p.Discontinued, false, true);

        Assert.Throws<InvalidOperationException>(() => query.ToQueryString());
    }



    // Each test gets its own in-memory database; it lives as long as the open connection,
    // which the context owns and closes on dispose. The context exists before anything that
    // can throw, and the guard disposes it (and so the connection) unless it is handed back.
    private static async Task<ShopContext> CreateSeededContextAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");

        var context = new ShopContext
        (
            connection,
            new DbContextOptionsBuilder<ShopContext>()
                .UseSqlite(connection)
                .Options
        );

        await using var guard = new DisposeUnlessKept(context);

        await connection.OpenAsync();

        await context.Database.EnsureCreatedAsync();

        context.Products.AddRange
        (
            new Product { Id = 1, Token = new Guid(1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), Day = new DateOnly(2026, 1, 1), Stamp = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), Name = "chair", Quantity = 150, Added = new DateTime(2026, 3, 31), Discontinued = true, Rating = 5 },
            new Product { Id = 2, Token = new Guid(2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), Day = new DateOnly(2026, 2, 1), Stamp = new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero), Name = "lamp", Quantity = 100, Added = new DateTime(2026, 4, 1), Rating = 2, Code = "b" },
            new Product { Id = 3, Token = new Guid(3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), Day = new DateOnly(2026, 3, 1), Stamp = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero), Name = "pencil", Quantity = 5, Added = new DateTime(2026, 5, 15) },
            new Product { Id = 4, Token = new Guid(4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), Day = new DateOnly(2026, 4, 1), Stamp = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero), Name = "ruler", Quantity = 10, Added = new DateTime(2026, 6, 30), Rating = 4, Code = "d" },
            new Product { Id = 5, Token = new Guid(5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), Day = new DateOnly(2026, 5, 1), Stamp = new DateTimeOffset(2026, 5, 1, 0, 0, 0, TimeSpan.Zero), Name = "stapler", Quantity = 50, Added = new DateTime(2026, 7, 1) }
        );

        await context.SaveChangesAsync();

        return guard.Keep(context);
    }



    // Disposes its target when the scope ends, unless Keep was called first.
    private sealed class DisposeUnlessKept : IAsyncDisposable
    {
        private IAsyncDisposable? _target;



        public DisposeUnlessKept(IAsyncDisposable target)
        {
            _target = target;
        }



        public T Keep<T>(T value)
        {
            _target = null;
            return value;
        }



        public ValueTask DisposeAsync() => _target?.DisposeAsync() ?? default;
    }



    private sealed class ShopContext : DbContext
    {
        private readonly SqliteConnection _connection;



        public ShopContext(SqliteConnection connection, DbContextOptions<ShopContext> options)
            : base(options)
        {
            _connection = connection;
        }



        public DbSet<Product> Products => Set<Product>();



        // Every test disposes with `await using`, so only the async path exists.
        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }



    private sealed class Product
    {
        public int Id { get; set; }



        public string Name { get; set; } = string.Empty;



        public int Quantity { get; set; }



        public DateTime Added { get; set; }



        public bool Discontinued { get; set; }



        public int? Rating { get; set; }



        public string? Code { get; set; }



        public Guid Token { get; set; }



        public DateOnly Day { get; set; }



        public DateTimeOffset Stamp { get; set; }
    }
}
#endif
