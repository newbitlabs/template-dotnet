#!
#:sdk Cake.Sdk
#:property TargetFramework=net11.0
#:package NewBitLabs.Cake

var rootProject = "cake.proj";
var srcProject = "src/dirs.proj";
var testProject = "test/dirs.proj";
var buildSettings = new DotNetMSBuildSettings().SetConfiguration("Release");

var target = Argument<string>("target");
ApplyPreReleaseArgument(buildSettings);

Information("Version: v{0}", GetInformationalVersion());

var renovate = AddRenovateTask();
var minVer = AddMinVerTask();

var restore = Task("Restore")
    .Does(() => DotNetRestore(rootProject, new()
    {
        MSBuildSettings = buildSettings
    }));

var build = Task("Build")
    .IsDependentOn(restore)
    .Does(() => DotNetBuild(rootProject, new()
    {
        MSBuildSettings = buildSettings,
        NoRestore = true,
    }));

var pack = Task("Pack")
    .IsDependentOn(build)
    .Does(() => CleanDirectory("packages"))
    .Does(() => DotNetPack(srcProject, new()
    {
        MSBuildSettings = buildSettings,
        NoRestore = true,
        NoBuild = true,
    }));

// MSBuild Test target (Microsoft.Testing.Platform): builds, then runs every test project per target framework.
var test = Task("Test")
    .IsDependentOn(build)
    .Does(() => DotNetBuild(testProject, new()
    {
        MSBuildSettings = buildSettings,
        NoRestore = true,
        ArgumentCustomization = args => args.Append("-t:Test"),
    }));

var pullRequest = Task("Pull-Request")
    .IsDependentOn(build)
    .IsDependentOn(test);

var checkVersion = AddCheckVersionTask()
    .IsDependentOn(pack);

var publish = AddNugetPushTask()
    .IsDependentOn(build)
    .IsDependentOn(test)
    .IsDependentOn(pack)
    .IsDependentOn(checkVersion);

RunTarget(target);
