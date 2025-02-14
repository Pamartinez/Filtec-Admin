using Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Models;

namespace Filtec.Data.Sql;

internal class SearchTagsHandler(IApplicationDbContext applicationDbContext)
    : BaseHandler<SearchTag>(applicationDbContext), ISearchTagsHandler
{
    public List<SearchTag> GetList(List<Guid> ids)
    {
        return new List<SearchTag>();
    }

    internal override string SqlSelectAll => "SELECT * FROM SearchTags";
    internal override string SqlSelectSingle => "SELECT * FROM SearchTags WHERE Id= @Id";
    internal override string SqlAdd => "INSERT INTO SearchTags ([Id],[TagName]) VALUES (@Id, @TagName)";

    internal override string SqlUpdate => @"UPDATE SearchTags 
	SET 
	   Id = @Id
      ,TagName = @TagName
      ,UpdateDateTime = @UpdateDateTime
 WHERE Id = @Id";

    internal override string SqlDelete => "DELETE FROM SearchTags WHERE Id= @Id";
}