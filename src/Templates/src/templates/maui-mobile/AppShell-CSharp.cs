namespace MauiApp._1;

public class AppShell : Shell
{
	public AppShell()
	{
		Items.Add(new ShellContent
		{
			Title = "Home",
			Route = nameof(MainPage),
			ContentTemplate = new DataTemplate(typeof(MainPage))
		});
	}
}
