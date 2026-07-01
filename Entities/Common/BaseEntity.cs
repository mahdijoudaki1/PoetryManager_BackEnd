using System;

namespace Entities
{
    public interface IEntity
    {
    }

    public interface IEntity<TKey> : IEntity
    {
        TKey Id { get; set; }
    }

    public abstract class BaseEntity<TKey> : IEntity<TKey>
    {
        public TKey Id { get; set; }
    }

    public abstract class BaseEntity : BaseEntity<int>
    {
        public BaseEntity()
        {
            CreateDate = DateTime.Now;
            IsDeleted = false;
        }
        public int CreateId { get; set; }
        public DateTime CreateDate { get; set; }
        public int? UpdateId { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
