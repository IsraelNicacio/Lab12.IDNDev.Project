using Lab12.IDNDev.Core.DomainObjects;

namespace Lab12.IDNDev.Core.Data;

public interface IRepository<T> : IDisposable where T : EntityBase;
