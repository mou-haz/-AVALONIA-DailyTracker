using DailyTracker.Base.Domain.Entities;

namespace DailyTracker.Base.Domain.Helpers;

public interface IHaveMany<THasOne> : IBaseEntity where THasOne : IBaseEntity
{
    ICollection<THasOne> Children { get; set; }

    

    ICollection<THasOne> GetChildren() => Children;

    void UpdateChildren(ICollection<THasOne> newChildren)
    {
        Children = newChildren;
    }

    void AddChild(THasOne newChild)
    {
        if (Children is null)
        {
            UpdateChildren(new List<THasOne>());
        }

        Children.Add(newChild);
    }

    void RemoveChild(THasOne newChild)
    {
        Children.Remove(newChild);
    }

    void ClearChildren() 
    {
        Children.Clear(); 
    }
}