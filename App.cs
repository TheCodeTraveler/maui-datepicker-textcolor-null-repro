namespace Repro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<App>().Build();
}

public class App : Application
{
	protected override Window CreateWindow(IActivationState? activationState) =>
		new(AutomatedCase.Name is string caseName ? AutomatedCase.CreatePage(caseName) : new ReproPage());
}
