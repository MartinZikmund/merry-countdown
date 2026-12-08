#nullable enable

using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Uno.UI.Composition.Skia;
using Uno.UI.Hosting;
using Uno.UI.Runtime.Uwp;
using Uno.UI.Runtime.Uwp.Interop;

namespace MerryCountdown.Uwp;

public static class Program
{
	[MTAThread]
	public static void Main()
	{
		// The app payload isn't in this head's deps.json, so the default context can't find it on its own.
		AssemblyLoadContext.Default.Resolving += ResolveFromAppDirectory;

		UwpCoreApplication.Run(Run);
	}

	// No Windows.* type is named here: both Uno's and the WinRT projections are in scope in this head.
	private static void Run(IUwpCoreWindowAdapter adapter)
	{
		var logPath = Path.Combine(adapter.ApplicationDataRootPath, "LocalState", "uno.log");
		AppDomain.CurrentDomain.UnhandledException += (_, e) => Log(logPath, $"Unhandled: {e.ExceptionObject}");

		try
		{
			adapter = LaunchArgumentsOverride.Apply(adapter, Path.Combine(adapter.ApplicationDataRootPath, "LocalState", "launch-arguments.txt"));
			Log(logPath, $"Starting on {adapter.DeviceFamily} / {adapter.DeviceForm}, arguments \"{adapter.LaunchArguments}\"");
			ApplyDemoDate(adapter.LaunchArguments, logPath);
			RunUno(adapter);
		}
		catch (Exception ex)
		{
			Log(logPath, $"Failed: {ex}");
			throw;
		}
	}

	// Kept apart so a missing assembly surfaces inside Run's try/catch rather than while jitting Run.
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void RunUno(IUwpCoreWindowAdapter adapter)
	{
		UnoPlatformHostBuilder.Create()
			.App(() => new MerryCountdown.App())
			.GraphicsBackend(SkiaBackend.CreateGraphicsProvider())
			.FontProvider(SkiaBackend.CreateFontProvider())
			.ImageEncoderDecoder(SkiaBackend.CreateImageDecoder())
			.GeometryFactory(SkiaBackend.CreateGeometryFactory())
			.UseUwp(adapter)
			.Build()
			.Run();
	}

	// "today=2026-12-09" among the launch arguments makes the app believe it's that day, for demo recordings.
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ApplyDemoDate(string arguments, string logPath)
	{
		foreach (var part in arguments.Split([' ', '&', ';'], StringSplitOptions.RemoveEmptyEntries))
		{
			if (part.StartsWith("today=", StringComparison.OrdinalIgnoreCase)
				&& DateOnly.TryParseExact(part["today=".Length..], "yyyy-MM-dd", out var today))
			{
				MerryCountdown.Services.SystemClock.DemoToday = today;
				Log(logPath, $"Demo date {today:yyyy-MM-dd}");
			}
		}
	}

	private static Assembly? ResolveFromAppDirectory(AssemblyLoadContext context, AssemblyName name)
	{
		var path = Path.Combine(AppContext.BaseDirectory, name.Name + ".dll");
		return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
	}

	private static void Log(string path, string message)
	{
		try
		{
			File.AppendAllText(path, $"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
		}
		catch
		{
		}
	}
}
