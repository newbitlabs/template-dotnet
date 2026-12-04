using Cake.Common.Tools.DotNet;
using Cake.Core;
using Cake.Core.IO;

// dotnet cake.cs --target=next-version [--increment=patch|minor|major]
public static class MinVerExtensions
{
    /// <summary>
    /// Runs <c>minver-cli</c> via <c>dotnet tool exec</c> (<c>dnx</c>) and returns the computed version, e.g. <c>1.2.4-alpha.0.3</c>.
    /// <paramref name="autoIncrement"/>: <c>major</c>, <c>minor</c> or <c>patch</c>, applied when HEAD is past the latest tag.
    /// Throws on non-zero exit code.
    /// </summary>
    public static string MinVer(this ICakeContext context, string tagPrefix, string autoIncrement)
    {
        var args = new ProcessArgumentBuilder()
            .Append("--tag-prefix").Append(tagPrefix)
            .Append("--auto-increment").Append(autoIncrement)
            .Append("--verbosity").Append("error");

        var output = Enumerable.Empty<string>();
        context.DotNetToolExecute("minver-cli@8.0.0", args, new()
        {
            SetupProcessSettings = settings => settings.RedirectStandardOutput = true,
            PostAction = process => output = process.GetStandardOutput().ToList(),
        });

        return output.Last().Trim();
    }
}

public static partial class Program
{
    /// <summary>
    /// Registers a task logging the next release tag: the <see cref="MinVerExtensions.MinVer"/> version without pre-release and build metadata.
    /// Logs the current tag instead if HEAD is already tagged.
    /// Argument: <c>--increment=patch|minor|major</c> (default <c>patch</c>).
    /// </summary>
    public static CakeTaskBuilder AddNextVersionTask(string name = "Next-Version", string tagPrefix = "v")
    {
        var increment = Argument<string>("increment", "patch");

        return Task(name)
            .Does(context =>
            {
                var version = context.MinVer(tagPrefix, increment);
                var release = version.Split('-', '+')[0];
                if (release == version.Split('+')[0])
                {
                    Information("HEAD is already tagged: {0}{1}", tagPrefix, release);
                    return;
                }

                Information("Current: {0}", version);
                Information("Next tag: {0}{1}", tagPrefix, release);
            });
    }
}
