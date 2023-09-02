using CommunityToolkit.Mvvm.DependencyInjection;
using Serilog;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;

namespace DailyTracker.Application.Services;

public sealed class LogService : ILogEventSink
{
    public LogService(ITextFormatter textFormatter)
    {
        _textFormatter = textFormatter;
    }

    private IEntityRepository<ApplogEntity> _logEntitiesRepository => Ioc.Default.GetService<IEntityRepository<ApplogEntity>>();
    private readonly ITextFormatter _textFormatter;

    private async Task LogErrorAsync(string source, string action,string description, Exception ex, CancellationToken cancellationToken = default)
    {
        var _exceptionDescriptionBuilder = new StringBuilder();
        _exceptionDescriptionBuilder.AppendLine(ex?.ToString());

        var deepException = ex?.InnerException;
        while (deepException != null)
        {
            _exceptionDescriptionBuilder.AppendLine($"{deepException.Message}: {deepException.ToString()}");
            deepException = deepException.InnerException;
        }

        await LogAsync(LogType.Error, source, action, $"Message: {ex?.Message} \r\n Error: {_exceptionDescriptionBuilder}", description, cancellationToken);
    }

    private async Task LogAsync(LogType type, string source, string action, string message, string description, CancellationToken cancellationToken = default)
    {
        var appLog = ApplogEntity.Create(
            type != LogType.Error,
            DateTime.Now,
            type,
            source,
            action,
            message,
            description);

        await _logEntitiesRepository.Insert(appLog,cancellationToken).ConfigureAwait(false);
        Ioc.Default.GetService<IMessenger>().Send(new EntitiesAddMessage<ApplogEntity>(new[] { appLog }));
    }

    public async void Emit(LogEvent logEvent)
    {
        using var stringWriter = new StringWriter();
        _textFormatter.Format(logEvent, stringWriter);

        if (!logEvent.Properties.TryGetValue(nameof(ApplogEntity.Source), out var _source))
        {
            _source = new ScalarValue("app operations");
        }

        if (!logEvent.Properties.TryGetValue(nameof(ApplogEntity.Operation), out var _operation))
        {
            _operation = new ScalarValue("app logging");
        }

        if (!logEvent.Properties.TryGetValue(nameof(ApplogEntity.Message), out var _messege))
        {
            _messege = new ScalarValue("operation done");
        }

        var _task = logEvent.Level switch
        {
            LogEventLevel.Error => LogErrorAsync(_source.ToString().Trim('\"'), _operation.ToString().Trim('\"'), stringWriter.ToString(), logEvent.Exception),
            LogEventLevel.Fatal => LogErrorAsync(_source.ToString(), _operation.ToString().Trim('\"'), stringWriter.ToString(), logEvent.Exception),
            _ => LogAsync(GetLogTypeFromLogLevel(logEvent.Level), _source.ToString().Trim('\"'), _operation.ToString().Trim('\"'), _messege.ToString().Trim('\"'), stringWriter.ToString())
        };

        await _task.ConfigureAwait(false);
    }

    private static LogType GetLogTypeFromLogLevel(LogEventLevel logEventLevel)
    {
        return logEventLevel switch
        {
            LogEventLevel.Fatal => LogType.Error,
            LogEventLevel.Error => LogType.Error,
            LogEventLevel.Warning => LogType.Warning,
            _ => LogType.Information
        };
    }
}

public static class LoggingExtensions
{
#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
    public static LoggerConfiguration UseDbLogService(
            this LoggerSinkConfiguration sinkConfiguration,
            LogEventLevel restrictedToMinimumLevel = LevelAlias.Minimum,
            string outputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
            IFormatProvider? formatProvider = null,
            LoggingLevelSwitch? levelSwitch = null)
    {
        if (sinkConfiguration == null)
        {
            throw new ArgumentNullException(nameof(sinkConfiguration));
        }

        if (outputTemplate == null)
        {
            throw new ArgumentNullException(nameof(outputTemplate));
        }

        var formatter = new MessageTemplateTextFormatter(outputTemplate, formatProvider);

        return sinkConfiguration.Sink(new LogService(formatter), restrictedToMinimumLevel, levelSwitch);
    }
}
#pragma warning restore CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.

/*
 using Serilog.Events;
using Serilog.Formatting;

namespace DailyTracker.Application.Services;

public enum LogRollingInterval
{
    Infinite,
    Year,
    Month
}

public sealed class LogService : ILogService
{
    readonly ITextFormatter _textFormatter;
    readonly Encoding? _encoding;
    readonly bool _buffered;
    readonly bool _shared;
    readonly bool _rollOnFileSizeLimit;

    public LogService(IMediator mediator)
        => _mediator = mediator;

    private readonly IMediator _mediator;

    public LogService(string path,
                              ITextFormatter textFormatter,
                              Encoding? encoding,
                              bool buffered,
                              bool shared,
                              LogRollingInterval rollingInterval)
    {
        if (path == null)
        {
            throw new ArgumentNullException(nameof(path));
        }

        var _currentLoggerStartDateLimit = rollingInterval switch {
            LogRollingInterval.Infinite => default,
            LogRollingInterval.Month => new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
            LogRollingInterval.Year => new DateTime(DateTime.Now.Year, 1, 1),
            _ => throw new NotImplementedException($"interval not implemented for LogService")
        };

        if (!LogContextIsReady(_currentLoggerStartDateLimit).)
        {

        }

        _textFormatter = textFormatter;
        _encoding = encoding;
        _buffered = buffered;
        _shared = shared;
    }

    public async Task LogErrorAsync(string source, string action, Exception ex)
    {
        var _exceptionDescriptionBuilder = new StringBuilder();
        _exceptionDescriptionBuilder.AppendLine(ex.ToString());

        var deepException = ex.InnerException;
        while (deepException != null)
        {
            _exceptionDescriptionBuilder.AppendLine($"{deepException.Message}: {deepException.ToString()}");
            deepException = deepException.InnerException;
        }

        await LogAsync(LogType.Error, source, action, ex.Message, _exceptionDescriptionBuilder.ToString());
    }

    public async Task LogAsync(LogType type, string source, string action, string message, string description)
    {
        var appLog = ApplogEntity.Create(
            type != LogType.Error,
            DateTime.Now,
            type,
            source,
            action,
            message,
            description);

        await _mediator.Send(new InsertEntityCommand<ApplogEntity>(appLog));
    }

    public async Task MarkAllAsReadAsync()
    {
        await _mediator.Send(new MarkLogsAsReadCommand());
    }

    public void Emit(LogEvent logEvent)
    {
        if (logEvent == null)
        {
            throw new ArgumentNullException(nameof(logEvent));
        }

        if (logEvent.Exception is not null)
        {
            await LogErrorAsync(logEvent.)
            return;
        }
    }

    private async Task<bool> LogContextIsReady(DateTime CurrentLoggerLimitStartDate, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new DeleteEntitiesByRequestCommand<ApplogEntity>(
                new BaseRequestConfig<ApplogEntity>(
                    Where: _ => _.Datetime < CurrentLoggerLimitStartDate && _.IsRead), false)
                , cancellationToken)
                .ConfigureAwait(false);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
 */