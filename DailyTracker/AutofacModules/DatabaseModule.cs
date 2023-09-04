namespace DailyTracker.Infrastructure.AutofacModules;

public sealed class DatabaseModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        ExtensionsMethodsHelper.ConfigureDapperTypeHandlers();

        builder.Register(
            componentContext =>
            {
                Debug.WriteLine("DatabaseModule");
                
                var localSettingService = componentContext.Resolve<ILocalSettingsService>();

                var _dataProviderType = localSettingService.DataProviderType;
                var _connectionString = localSettingService.SQLConnectionString;

                if (string.IsNullOrWhiteSpace(_connectionString) && _dataProviderType == DataProviderType.SQLite)
                {
                    _connectionString = localSettingService.SqliteDbName.GetFullPath().GetAsSqliteConnectionString();
                }

                var _dataStorageFactory = componentContext.Resolve<IDataStorageFactory>();

                return _dataStorageFactory.GetDataStorage(_dataProviderType, _connectionString) as PersistanceDbContext;
            })
            .As<IDataStorage>()
            .AsSelf()
            .InstancePerDependency();

        builder.RegisterType<DataStorageFactory>()
            .As<IDataStorageFactory>()
            .InstancePerDependency();

        builder.RegisterGeneric((context, types, @params) => new RepositoryFactory(context.Resolve<PersistanceDbContext>()).GetResositoryForType(types.First()))
            .As(typeof(IEntityRepository<>))
            .InstancePerDependency();

        builder.RegisterType<LoggingDbContext>()
            .AsSelf()
            .AsImplementedInterfaces()
            .InstancePerDependency();
    }
}