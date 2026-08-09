/*
"builtin_class_member_offsets.json
"builtin_class_sizes.json
"builtin_classes.json
"classes.json
"global_constants.json
"global_enums.json
"header.json
"native_structures.json
"singletons.json
"utility_functions.json
*/

using gdt.gresource.forastro.data.res;

public interface IExtendedApi<T> {
	public static string JsonKey;
	public static string JsonFile;
	public static List<T> LoadAll;
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.builtin_classes {
	public partial class BuiltinClasses : IExtendedApi<BuiltinClasses> {
		public static string JsonKey = "builtin_classes";
		public static string JsonFile = JsonKey + ".json";

		public static List<BuiltinClasses> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = BuiltinClasses.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.builtin_class_member_offsets {
	public partial class BuiltinClassMemberOffsets : IExtendedApi<BuiltinClassMemberOffsets> {
		public static string JsonKey = "builtin_class_member_offsets";
		public static string JsonFile = JsonKey + ".json";

		public static List<BuiltinClassMemberOffsets> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = BuiltinClassMemberOffsets.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.builtin_class_sizes {
	public partial class BuiltinClassSizes : IExtendedApi<BuiltinClassSizes> {
		public static string JsonKey = "builtin_class_sizes";
		public static string JsonFile = JsonKey + ".json";

		public static List<BuiltinClassSizes> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = BuiltinClassSizes.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.classes {
	public partial class Classes : IExtendedApi<Classes> {
		public static string JsonKey = "classes";
		public static string JsonFile = JsonKey + ".json";

		public static List<Classes> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = Classes.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.global_constants {
	public partial class GlobalConstants : IExtendedApi<GlobalConstants> {
		public static string JsonKey = "global_constants";
		public static string JsonFile = JsonKey + ".json";

		public static List<GlobalConstants> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = GlobalConstants.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.global_enums {
	public partial class GlobalEnums : IExtendedApi<GlobalEnums> {
		public static string JsonKey = "global_enums";
		public static string JsonFile = JsonKey + ".json";

		public static List<GlobalEnums> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = GlobalEnums.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.header {
	public partial class Header : IExtendedApi<Header> {
		public static string JsonKey = "header";
		public static string JsonFile = JsonKey + ".json";

		public static Header LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = Header.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.native_structures {
	public partial class NativeStructures : IExtendedApi<NativeStructures> {
		public static string JsonKey = "native_structures";
		public static string JsonFile = JsonKey + ".json";

		public static List<NativeStructures> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = NativeStructures.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.singletons {
	public partial class Singletons : IExtendedApi<Singletons> {
		public static string JsonKey = "singletons";
		public static string JsonFile = JsonKey + ".json";

		public static List<Singletons> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = Singletons.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}

namespace gdt.gresource.forastro.data.res.godot_mono_extension_api.utility_functions {
	public partial class UtilityFunctions : IExtendedApi<UtilityFunctions> {
		public static string JsonKey = "utility_functions";
		public static string JsonFile = JsonKey + ".json";

		public static List<UtilityFunctions> LoadAll() {
			var thisFile = Src.GetThisFilePath();
			var path = Path.Join(thisFile, "json", JsonFile);
			StreamReader sr = new StreamReader(path);
			var t1 = UtilityFunctions.FromJson(sr.ReadToEnd());
			return t1;
		}
	}
}
