using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using DailyTracker.Base.Domain.Entities;

namespace DailyTracker.Base.Domain.Helpers;

public interface IHaveOne<TOne> : IBaseEntity where TOne : IBaseEntity
{
    //[Projectable]
    long? GetParentId();

    //[Projectable]
    public long? SetParentId(long? Id);
}