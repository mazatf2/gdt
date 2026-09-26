using System.Diagnostics;
using System.Runtime.CompilerServices;
using gdt.gresource.forastro.data.res.godot_repos;
using gdt.gresource.forastro.data.res.godot_repos.@class;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;

//requires <OutputType>exe</OutputType> or assembly is "missing"

namespace gdt.gresource.forastro.data.res;

public static class Src {
	public static string GetThisFilePath([CallerFilePath] string? path = null) {
		var dir = Path.GetDirectoryName(path);
		return dir;
	}
}

public class ChangeVersion {
	public static string thisFileDir = Src.GetThisFilePath();
	public static string godotEngineRepoDir = Path.Join(thisFileDir, "godot_repos/.godot");
	public static string reposDir = Path.Join(thisFileDir, "godot_repos");

	public static void GetGodotRepo() {
		var cloneInfo = new ProcessStartInfo("git", $"clone https://github.com/godotengine/godot.git {godotEngineRepoDir} --depth 1") {
			WorkingDirectory = thisFileDir,
		};
		var clone = Process.Start(cloneInfo);
		clone.WaitForExit();

		var tagsInfo = new ProcessStartInfo("git", "fetch --tags --depth 1") {
			WorkingDirectory = godotEngineRepoDir,
		};
		var tags = Process.Start(tagsInfo);
		tags.WaitForExit();

		var switchBranchInfo = new ProcessStartInfo("git", "checkout tags/4.7.2-stable") {
			WorkingDirectory = godotEngineRepoDir,
		};
		var switchBranch = Process.Start(switchBranchInfo);
		switchBranch.WaitForExit();
	}

	/*public static void Xsd2Cs() {
		File.Copy(Path.Join(godotEngineRepoDir, "/doc/class.xsd"), Path.Join(reposDir, "DocClass.xsd"), overwrite: true);

		var createConfigInfo = new ProcessStartInfo("dotnet", "linqtoxsd config -e DocClass.xsd") {
			WorkingDirectory = reposDir,
		};
		var createConfig = Process.Start(createConfigInfo);
		createConfig.WaitForExit();

		var genFromConfigInfo = new ProcessStartInfo("dotnet", "linqtoxsd gen DocClass.xsd -c ./DocClass.xsd.config") {
			WorkingDirectory = reposDir,
		};
		var genFromConfig = Process.Start(genFromConfigInfo);
		genFromConfig.WaitForExit();
	}*/

	public static void ExtensionApiTypes() {
		var extension_api_dir = Path.Join(thisFileDir, "/godot_mono_extension_api/json");
		var gen_output_dir = Path.Join(thisFileDir, "/godot_mono_extension_api");
		Matcher matcher = new() { };
		matcher.AddInclude("*.json");
		var exec = matcher.Execute(new DirectoryInfoWrapper(new DirectoryInfo(extension_api_dir)));

		foreach (var match in exec.Files) {
			var src = Path.Join(extension_api_dir, match.Path);
			var className = Path.GetFileNameWithoutExtension(match.Path);

			var @namespace = $"gdt.gresource.forastro.data.res.godot_mono_extension_api." + className;

			var sb = new StringWriter();
			sb.Write(char.ToUpperInvariant(className[0]));

			for (var i = 1; i < className.Length; i++) {
				var c = className[i];
				if (c == '_') {
					i++;
					sb.Write(char.ToUpperInvariant(className[i]));
					continue;
				}

				sb.Write(c);
			}

			sb.Write(".cs");
			var outTarget = Path.Join(gen_output_dir, sb.ToString());

			var genFromConfigInfo = new ProcessStartInfo("bunx", $"""quicktype --src {src} --src-lang json --lang cs --csharp-version 8 --namespace {@namespace} --no-dateonly-timeonly-converters --check-required --array-type list --top-level "@{className}" --out {outTarget}""") {
				WorkingDirectory = gen_output_dir,
			};
			var genFromConfig = Process.Start(genFromConfigInfo);
			genFromConfig.WaitForExit();
		}
	}

	public static void GlobXmlDocs() {
		var output = new Dictionary<string, DocClassesIndexByFilename>();
		Matcher matcher = new() { };
		matcher.AddInclude("**/*.xml");
		var exec = matcher.Execute(new DirectoryInfoWrapper(new DirectoryInfo(godotEngineRepoDir)));

		foreach (var (index, file) in exec.Files.Index()) {
			var xmlPath = Path.Join(godotEngineRepoDir, file.Path);
			var fileName = Path.GetFileNameWithoutExtension(file.Path);
			var t = File.ReadLines(xmlPath);
			using var gen = t.GetEnumerator();
			gen.MoveNext();

			for (var i = 0; i < 3; i++) {
				if (gen.Current == null) {
					Console.WriteLine(xmlPath + " is null");
					continue;
				}

				var isDoc = gen.Current.Contains("<class name=");
				if (isDoc) {
					var doc = @class.Load(xmlPath);
					output.Add(fileName, new(fileName: fileName, className: doc.name, repoPath: file.Path));

					break;
				}

				gen.MoveNext();
			}
		}

		DocClassesIndexByFilename.Save(output);
	}
}
/*
--framework NewtonSoft|SystemTextJson                       Serialization framework
--array-type array|list                                     Use T[] or List<T>
--density normal|dense                                      Property density
--namespace NAME                                            Generated namespace
--csharp-version 5|6|8                                      C# version
--[no-]virtual                                              Generate virtual properties (off by default)
--any-type object|dynamic                                   Type to use for "any"
--number-type double|decimal                                Type to use for numbers
--features complete|attributes-only                         Output features
--[no-]just-types                                           Plain types only (off by default)
--base-class EntityData|Object                              Base class
--[no-]check-required                                       Fail if required properties are missing (off by default)
--[no-]keep-property-name                                   Keep original field name generate (off by default)
--[no-]dateonly-timeonly-converters                         Emit DateOnly/TimeOnly converters (requires .NET 6 or
															later) (on by default)
*/

public class Program {
	static void Main(string[] args) { }
}
