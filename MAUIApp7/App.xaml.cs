using Microsoft.Extensions.DependencyInjection;

namespace MAUIApp7;

public partial class App : Application
{
    public static StudentRepository StudentRepo { get; private set; }

    public App(StudentRepository repo)
    {
        InitializeComponent();
        StudentRepo = repo;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
