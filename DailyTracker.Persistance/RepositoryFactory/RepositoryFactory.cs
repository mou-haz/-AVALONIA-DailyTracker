using DailyTracker.Domain.Repositories;

namespace DailyTracker.Persistance.Repositories;

public class RepositoryFactory : IRepositoryFactory
{
    private readonly PersistanceDbContext _dbContext;

    public RepositoryFactory(PersistanceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IBaseEntityRepository GetResositoryForType(Type entityType)
    {
        if (!entityType.IsDerivedFromType<IBaseEntity>())
        {
            throw new ArgumentException("[RepositoryFactory] can't get repository for non domain entities");
        }

        var methodInfo = GetType().GetMethod(nameof(GetGenericRepository))
            .MakeGenericMethod(entityType);

        return methodInfo.Invoke(this, null) as IBaseEntityRepository;
    }

    public IEntityRepository<TEntity> GetGenericRepository<TEntity>() where TEntity : class, IBaseEntity
    {
        if (typeof(TEntity) == typeof(ApplogEntity))
        {
            return new BaseEntityRepositoryForSQLite<TEntity>(new LoggingDbContext());
        }
        
        BaseEntityRepository<TEntity> result = _dbContext.Database switch
        {
            var db when db.IsMySql() => new BaseEntityRepositoryForMySQL<TEntity>(_dbContext),
            var db when db.IsSqlServer() => new BaseEntityRepositoryForSQLServer<TEntity>(_dbContext),
            var db when db.IsSqlite() => new BaseEntityRepositoryForSQLite<TEntity>(_dbContext),
            _ => new BaseEntityRepositoryForSQLite<TEntity>(_dbContext)
        };

        ConfigureRepositoryForEntityType(result);

        return result;
    }

    private void ConfigureRepositoryForEntityType<TEntity>(BaseEntityRepository<TEntity> entityRepository) where TEntity : class, IBaseEntity
    {
        switch (typeof(TEntity))
        {
            case Type t when t == typeof(FinanceEntity):
                (entityRepository as BaseEntityRepository<FinanceEntity>)
                    .ConfigureBaseGetter(
                    (source, request) =>
                    {
                        if (request == null)
                        {
                            return source;
                        }

                        var temp = source.HandleQuery(request);

                        if (request.AdditionalConfig is null)
                        {
                            return temp;
                        }

                        if (request.AdditionalConfig is FinanceAdditionalConfig finConfig && finConfig.IncludeWallet)
                        {
                            temp = temp.Include(_ => _.Wallet);
                        }

                        return temp;
                    });
                break;

            case Type t when t == typeof(TodoEntity):
                (entityRepository as BaseEntityRepository<TodoEntity>)
                    .ConfigureChildHandler(GetGenericRepository<CheckpointEntity>(), _ => _.Checkpoints)
                    .ConfigureBaseGetter(
                    (source, request) =>
                    {
                        if (request == null)
                        {
                            return source;
                        }

                        var temp = source.HandleQuery(request);

                        if (request.AdditionalConfig is null)
                        {
                            return temp;
                        }

                        if ((request.AdditionalConfig is TodoAdditionalConfig todoConfig && todoConfig.IncludeCheckpoints) || request.AdditionalConfig.IncludeAllChildren)
                        {
                            temp = temp.Include(_ => _.Checkpoints);
                        }

                        return temp;
                    });
                break;

            case Type t when t == typeof(WalletEntity):
                (entityRepository as BaseEntityRepository<WalletEntity>)
                    .ConfigureChildHandler(GetGenericRepository<FinanceEntity>(), _ => _.Finances)
                    .ConfigureBaseGetter(
                    (source, request) =>
                    {
                        if (request == null)
                        {
                            return source;
                        }

                        var temp = source.HandleQuery(request);


                        if (request.AdditionalConfig is null)
                        {
                            return temp;
                        }

                        if ((request.AdditionalConfig is WalletAdditionalConfig walletRequestConfig && walletRequestConfig.IncludeFinances) 
                        || request.AdditionalConfig.IncludeAllChildren)
                        {
                            temp = temp.Include(_ => _.Finances);
                        }

                        return temp;
                    });
                break;

            case Type t when t == typeof(NoteEntity):
                (entityRepository as BaseEntityRepository<NoteEntity>)
                    .ConfigureChildHandler(GetGenericRepository<NotepointEntity>(), _ => _.Notepoints)
                    .ConfigureBaseGetter(
                    (source, request) =>
                    {
                        if (request == null)
                        {
                            return source;
                        }

                        var temp = source.HandleQuery(request);

                        if (request.AdditionalConfig is null)
                        {
                            return temp;
                        }

                        if ((request.AdditionalConfig is NoteAdditionalConfig noteRequestConfig && noteRequestConfig.IncludeNotepoints) 
                        || request.AdditionalConfig.IncludeAllChildren)
                        {
                            temp = temp.Include(_ => _.Notepoints);
                        }

                        return temp;
                    });
                break;

            case Type t when t == typeof(ProcessEntity):
                (entityRepository as BaseEntityRepository<ProcessEntity>)
                    .ConfigureChildHandler(GetGenericRepository<ShortcutEntity>(), _ => _.Shortcuts)
                    .ConfigureBaseGetter(
                    (source, request) =>
                    {
                        if (request == null)
                        {
                            return source;
                        }

                        var temp = source.HandleQuery(request);

                        if (request.AdditionalConfig is null)
                        {
                            return temp;
                        }

                        if ((request.AdditionalConfig is ProcessAdditionalConfig processRequestConfig && processRequestConfig.IncludeShortcutsChildren)
                        || request.AdditionalConfig.IncludeAllChildren)
                        {
                            temp = temp.Include(_ => _.Shortcuts);
                        }

                        return temp;
                    });
                break;
            
            case Type t when t == typeof(ShortcutEntity):
                (entityRepository as BaseEntityRepository<ShortcutEntity>)
                    .ConfigureChildHandler(null, _ => _.Shortcuts)
                    .ConfigureChildHandler(GetGenericRepository<ShortcutAccessEntity>(), _ => _.AccessHistory)
                    .ConfigureBaseGetter(
                    (source, request) =>
                    {
                        if (request == null)
                        {
                            return source;
                        }

                        var temp = source.HandleQuery(request);

                        if (request.AdditionalConfig is null)
                        {
                            return temp;
                        }

                        if (request.AdditionalConfig is ShortcutAdditionalConfig shortcutRequestConfig && shortcutRequestConfig.IncludeProcess)
                        {
                            temp = temp.Include(_ => _.Process);
                        }

                        if ((request.AdditionalConfig is ShortcutAdditionalConfig shortcutRequestConfig2 && shortcutRequestConfig2.IncludeAccess) || request.AdditionalConfig.IncludeAllChildren)
                        {
                            temp = temp.Include(_ => _.AccessHistory);
                        }

                        return temp;
                    });
                break;
            default:
                break;
        }
    }
}