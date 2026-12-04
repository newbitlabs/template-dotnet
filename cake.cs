#!
#:sdk Cake.Sdk
#:property TargetFramework=net11.0
#:property IncludeAdditionalFiles=cake/**/*.cs

var configuration = "Release";
var version = ThisAssembly.Info.InformationalVersion;
var rootProject = "cake.proj";
var srcProject = "src/dirs.proj";
var testProject = "test/dirs.proj";

Information("Version: v{0}, Configuration: {1}", version, configuration);

var target = Argument<string>("target");

var renovate = AddRenovateTask();
var nextVersion = AddNextVersionTask();

var restore = Task("Restore")
    .Does(() => DotNetRestore(rootProject));

var build = Task("Build")
    .IsDependentOn(restore)
    .Does(() => DotNetBuild(rootProject, new() { Configuration = configuration, NoRestore = true }));

var pack = Task("Pack")
    .IsDependentOn(build)
    .Does(() => CleanDirectory("packages"))
    .Does(() => DotNetPack(srcProject, new() { NoRestore = true, NoBuild = true }));

// MSBuild Test target (Microsoft.Testing.Platform): builds, then runs every test project per target framework.
var test = Task("Test")
    .IsDependentOn(build)
    .Does(() => DotNetBuild(testProject, new()
    {
        Configuration = configuration,
        NoRestore = true,
        MSBuildSettings = new DotNetMSBuildSettings().WithTarget("Test"),
    }));

var pullRequest = Task("Pull-Request")
    .IsDependentOn(build)
    .IsDependentOn(test);

var publish = AddNugetPush()
    .IsDependentOn(build)
    .IsDependentOn(test)
    .IsDependentOn(pack);

RunTarget(target);
