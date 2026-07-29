using Filtec.Data.Json;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Admin.Tests;

/// <summary>
/// The JSON backend is what Development and QA run on, and it answered differently from SQL for the
/// same call. Each fact here is one of those divergences.
/// </summary>
public class JsonHandlerTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "filtec-json-tests-" + Guid.NewGuid());
    private readonly FolderJson _config;

    public JsonHandlerTests()
    {
        Directory.CreateDirectory(_folder);
        _config = new FolderJson { Path = _folder };
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder)) Directory.Delete(_folder, recursive: true);
    }

    /// <summary>A concrete handler over the shared base, so the base's own behaviour is what is tested.</summary>
    private sealed class TagHandler(FolderJson folder) : Handler<SearchTag>(folder, "tags-under-test.json");

    // ─── Update ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_UnknownId_ReturnsFalseInsteadOfThrowing()
    {
        // Repo.FindIndex returned -1 and the old code indexed Repo[-1], throwing
        // ArgumentOutOfRangeException out of a service call and tearing down the circuit. SQL's UPDATE
        // simply affects no rows and reports false.
        var handler = new TagHandler(_config);

        var act = async () => await handler.UpdateAsync(new SearchTag { Id = Guid.NewGuid(), Name = "Fantasma" });

        await act.Should().NotThrowAsync();
        (await handler.UpdateAsync(new SearchTag { Id = Guid.NewGuid(), Name = "Fantasma" })).Should().BeFalse();
    }

    [Fact]
    public async Task UpdateAsync_KnownId_ReplacesTheRecord()
    {
        var handler = new TagHandler(_config);
        var tag = new SearchTag { Name = "Original" };
        await handler.AddAsync(tag);

        var ok = await handler.UpdateAsync(new SearchTag { Id = tag.Id, Name = "Renombrada" });

        ok.Should().BeTrue();
        (await handler.GetAsync(tag.Id))!.Name.Should().Be("Renombrada");
    }

    // ─── Remove ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task RemoveAsync_UnknownId_ReturnsFalse()
    {
        // An unconditional true made deleting an already-gone record report success.
        var handler = new TagHandler(_config);

        (await handler.RemoveAsync(Guid.NewGuid())).Should().BeFalse();
    }

    [Fact]
    public async Task RemoveAsync_KnownId_RemovesAndReportsTrue()
    {
        var handler = new TagHandler(_config);
        var tag = new SearchTag { Name = "Temporal" };
        await handler.AddAsync(tag);

        (await handler.RemoveAsync(tag.Id)).Should().BeTrue();
        (await handler.GetAsync(tag.Id)).Should().BeNull();
    }

    // ─── Login lookup ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData("pmartinez")]
    [InlineData("PMartinez")]
    [InlineData("PMARTINEZ")]
    public async Task GetByUserNameAsync_IsCaseInsensitive(string typed)
    {
        var handler = new UserAccountsHandler(_config);
        await handler.AddAsync(new UserAccount { UserName = "pmartinez", Password = "x", EmployeeId = Guid.NewGuid() });

        (await handler.GetByUserNameAsync(typed)).Should().NotBeNull();
    }

    [Fact]
    public async Task GetByUserNameAsync_TwoAccountsShareTheLogin_RefusesRatherThanGuessing()
    {
        // UserName has no UNIQUE constraint in either backend. Returning whichever row came first let
        // the same credentials sign in as a different person depending on file order; SQL's
        // QuerySingleOrDefault already fails closed here.
        var handler = new UserAccountsHandler(_config);
        await handler.AddAsync(new UserAccount { UserName = "duplicado", Password = "a", EmployeeId = Guid.NewGuid() });
        await handler.AddAsync(new UserAccount { UserName = "DUPLICADO", Password = "b", EmployeeId = Guid.NewGuid() });

        (await handler.GetByUserNameAsync("duplicado")).Should().BeNull();
    }

    [Fact]
    public async Task RemoveByEmployeeAsync_NoAccount_ReturnsFalse()
    {
        var handler = new UserAccountsHandler(_config);

        (await handler.RemoveByEmployeeAsync(Guid.NewGuid())).Should().BeFalse();
    }

    // ─── Supplier contact timestamps ───────────────────────────────────────────

    [Fact]
    public async Task Suppliers_AddAsync_StampsEveryContact()
    {
        // The stamp was guarded by `if (c.IsUpdate)` — the Update path's condition, false for a new
        // contact — so contacts on a new supplier persisted with default(DateTime).
        var handler = new SuppliersHandler(_config);
        var supplier = new Supplier
        {
            Name = "Químicos del Valle",
            SupplierContact = [new SupplierContact { Name = "Ana", Phone = "8888-0000" }]
        };

        await handler.AddAsync(supplier);

        var stored = (await handler.GetAsync(supplier.Id))!.SupplierContact.Single();
        stored.CreateDateTime.Should().NotBe(default);
        stored.UpdateDateTime.Should().NotBe(default);
    }

    [Fact]
    public async Task Suppliers_UpdateAsync_StampsAContactAddedWhileEditing()
    {
        var handler = new SuppliersHandler(_config);
        var supplier = new Supplier
        {
            Name = "Envases Tico",
            SupplierContact = [new SupplierContact { Name = "Luis", Phone = "8888-1111" }]
        };
        await handler.AddAsync(supplier);

        supplier.SupplierContact.Add(new SupplierContact { Name = "Marta", Phone = "8888-2222" });
        await handler.UpdateAsync(supplier);

        var added = (await handler.GetAsync(supplier.Id))!.SupplierContact.Single(c => c.Name == "Marta");
        added.CreateDateTime.Should().NotBe(default);
    }
}
