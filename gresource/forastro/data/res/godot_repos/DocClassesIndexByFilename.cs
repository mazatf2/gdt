using System.Text.Json;

namespace gdt.gresource.forastro.data.res.godot_repos;

using Dict_string_DocClassesIndexByFilename = Dictionary<string, DocClassesIndexByFilename>;

public class DocClassesIndexByFilename(string fileName, string className, string repoPath) {
	public string FileName { get; set; } = fileName;
	public string ClassName { get; set; } = className;
	public string RepoPath { get; set; } = repoPath;

	private static string _jsonPath = Path.Join(ChangeVersion.reposDir, "docclasses_index_by_filename.json");

	public static void Save(in Dict_string_DocClassesIndexByFilename data) {
		var temp = JsonSerializer.Serialize(data);
		File.WriteAllText(Path.Join(ChangeVersion.reposDir, "docclasses_index_by_filename.json"), temp);
	}

	public static Dict_string_DocClassesIndexByFilename LoadAll() {
		var temp = JsonSerializer.Deserialize<Dict_string_DocClassesIndexByFilename>(File.OpenRead(_jsonPath));
		return temp;
	}

	public static List<@class.@class> LoadAllToObj() {
		var temp = JsonSerializer.Deserialize<Dict_string_DocClassesIndexByFilename>(File.OpenRead(_jsonPath));
		var list = new List<@class.@class>();
		foreach (var xmlInfo in temp) {
			var temp1 = @class.@class.Load(Path.Join(ChangeVersion.godotEngineRepoDir, xmlInfo.Value.RepoPath));
			list.Add(temp1);
		}

		return list;
	}
}
