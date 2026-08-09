using System.Diagnostics;
using System.Text.Json;
using System.Xml.Serialization;
using gdt.gresource.forastro.data.res;
using gdt.gresource.forastro.data.res.godot_repos.@class;
using gdt.gresource.forastro.data.res.godot_repos.@class.tutorials;

// ReSharper disable InconsistentNaming

namespace gdt.gresource.forastro.data.res.godot_repos.@class.tutorials {
	public record link {
		[XmlAttribute] public string? title;
		[XmlText] public string textContent = "";
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class.constructor {
	[XmlType(AnonymousType = true)]
	[Serializable]
	public record @return {
		[XmlAttribute] public string type;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool? "XmlAttribute/XmlText cannot be used to encode complex types"
		[XmlIgnore] public bool is_bitfieldSpecified;
	}

	[XmlType(AnonymousType = true)]
	[Serializable]
	public record param {
		[XmlAttribute] public byte index;
		[XmlAttribute] public string name;
		[XmlAttribute] public string type;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool
		[XmlIgnore] public bool is_bitfieldSpecified;
		[XmlAttribute] public string? @default;
	}

	public record constructor {
		[XmlAttribute] public string? name;
		[XmlAttribute] public string? qualifiers;
		[XmlElement] public required param[] param;
		[XmlElement] public required @return[] @return;
		[XmlElement] public required string description;
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class.method {
	[XmlType(AnonymousType = true)]
	[Serializable]
	public record @return {
		[XmlAttribute] public string type;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool?
		[XmlIgnore] public bool is_bitfieldSpecified;
	}

	[XmlType(AnonymousType = true)]
	public record return_error {
		[XmlAttribute] public byte number;
	}

	[XmlType(AnonymousType = true)]
	[Serializable]
	public record param {
		[XmlAttribute] public byte index;
		[XmlAttribute] public string name;
		[XmlAttribute] public string type;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool?
		[XmlIgnore] public bool is_bitfieldSpecified;
		[XmlAttribute] public string? @default;
	}

	[Serializable]
	public record method {
		[XmlAttribute] public string? name;
		[XmlAttribute] public string? qualifiers;
		[XmlAttribute] public bool is_deprecated; //deprecated bool?
		[XmlIgnore] public bool is_deprecatedSpecified;
		[XmlAttribute] public bool is_experimental; //deprecated bool?
		[XmlIgnore] public bool is_experimentalSpecified;
		[XmlAttribute] public string? deprecated;
		[XmlAttribute] public string? experimental;
		[XmlAttribute] public string? keywords;
		[XmlElement] public required @return[] @return;
		[XmlElement] public required return_error[] return_error;
		[XmlElement] public required param[] param;
		[XmlElement] public string description;
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class.member {
	[Serializable]
	public record member {
		[XmlAttribute] public required string name;
		[XmlAttribute] public required string type;
		[XmlAttribute] public required string setter;
		[XmlAttribute] public required string getter;
		[XmlAttribute] public string? overrides;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool?
		[XmlIgnore] public bool is_bitfieldSpecified;
		[XmlAttribute] public string? @default;
		[XmlAttribute] public bool is_deprecated; //deprecated bool?
		[XmlIgnore] public bool is_deprecatedSpecified;
		[XmlAttribute] public bool is_experimental; //deprecated bool?
		[XmlIgnore] public bool is_experimentalSpecified;
		[XmlAttribute] public string? deprecated;
		[XmlAttribute] public string? experimental;
		[XmlAttribute] public string? keywords;
		[XmlText] public required string textContent;
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class.signal {
	[XmlType(AnonymousType = true)]
	public record param {
		[XmlAttribute] public byte index;
		[XmlAttribute] public string name;
		[XmlAttribute] public string type;
		[XmlAttribute] public string? keywords;
	}

	[Serializable]
	public record signal {
		[XmlAttribute] public string? name;
		[XmlAttribute] public bool is_deprecated; //deprecated bool?
		[XmlIgnore] public bool is_deprecatedSpecified;
		[XmlAttribute] public bool is_experimental; //deprecated bool?
		[XmlIgnore] public bool is_experimentalSpecified;
		[XmlAttribute] public string? deprecated;
		[XmlAttribute] public string? experimental;
		public param[] param;
		public required string description;
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class.constant {
	[Serializable]
	public record constant {
		[XmlAttribute] public required string name;
		[XmlAttribute] public required string value;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool?
		[XmlIgnore] public bool is_bitfieldSpecified;
		[XmlAttribute] public bool is_deprecated; //deprecated bool?
		[XmlIgnore] public bool is_deprecatedSpecified;
		[XmlAttribute] public bool is_experimental; //deprecated bool?
		[XmlIgnore] public bool is_experimentalSpecified;
		[XmlAttribute] public string? deprecated;
		[XmlAttribute] public string? experimental;
		[XmlAttribute] public string? keywords;
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class.annotation {
	[Serializable]
	[XmlType(AnonymousType = true)]
	public record @return {
		[XmlAttribute] public required string type;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool?
		[XmlIgnore] public bool is_bitfieldSpecified;
	}

	[Serializable]
	[XmlType(AnonymousType = true)]
	public record param {
		[XmlAttribute] public string index;
		[XmlAttribute] public string name;
		[XmlAttribute] public string type;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool?
		[XmlIgnore] public bool is_bitfieldSpecified;
		[XmlAttribute] public string? @default;
	}

	public record annotation {
		[XmlAttribute] public string? name;
		[XmlAttribute] public string? qualifiers;
		[XmlAttribute] public string? keywords;
		public param[] param;
		public string description;
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class.theme_item {
	public record theme_item {
		[XmlAttribute] public required string name;
		[XmlAttribute] public required string data_type;
		[XmlAttribute] public required string type;
		[XmlAttribute] public string? @default;
		[XmlAttribute] public string? deprecated;
		[XmlAttribute] public string? experimental;
		[XmlAttribute] public string? keywords;
		[XmlText] public required string textContent;
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class.@operator {
	[Serializable]
	[XmlType(AnonymousType = true)]
	public record @return {
		[XmlAttribute] public required string type;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool?
		[XmlIgnore] public bool is_bitfieldSpecified;
	}

	[Serializable]
	[XmlType(AnonymousType = true)]
	public record param {
		[XmlAttribute] public string index;
		[XmlAttribute] public string name;
		[XmlAttribute] public string type;
		[XmlAttribute] public string? @enum;
		[XmlAttribute] public bool is_bitfield; //bool?
		[XmlIgnore] public bool is_bitfieldSpecified;
		[XmlAttribute] public string? @default;
	}

	public record @operator {
		[XmlAttribute] public string? name;
		[XmlAttribute] public string? qualifiers;
		public @return[] @return;
		public param[] param;
		public required string description;
	}
}

namespace gdt.gresource.forastro.data.res.godot_repos.@class {
	[Serializable]
	public record @class {
		[XmlAttribute] public required string name;
		[XmlAttribute] public string? inherits;
		[XmlAttribute] public string? api_type;
		[XmlAttribute] public float version; //float? deprecated
		[XmlIgnore] public bool versionSpecified;
		[XmlAttribute] public bool is_deprecated; //bool? deprecated
		[XmlIgnore] public bool is_deprecatedSpecified;
		[XmlAttribute] public bool is_experimental; //bool? deprecated
		[XmlIgnore] public bool is_experimentalSpecified;
		[XmlAttribute] public string? deprecated;
		[XmlAttribute] public string? experimental;
		[XmlAttribute] public string? keywords;
		public string brief_description;
		public required string description;
		public required link[] tutorials;
		public required constructor.constructor[] constructors;
		public required method.method[] methods;
		public required member.member[] members;
		public required signal.signal[] signals;
		public required constant.constant[] constants;
		public required annotation.annotation[] annotations;
		public required theme_item.theme_item[] theme_items;
		public required @operator.@operator[] operators;

		[XmlAttribute(Namespace = "http://www.w3.org/2001/XMLSchema-instance", AttributeName = "noNamespaceSchemaLocation")]
		public string xsi_noNamespaceSchemaLocation = "DocClass.xsd";

		public static @class Load(string filepath) {
			var serializer = new XmlSerializer(typeof(@class));
			var file = File.OpenRead(filepath);
			var obj = (@class)serializer.Deserialize(file);
			return obj;
		}
	}
}

namespace MyNamespace {
	public class Testrun1 {
		public static void testrun1() {
			var doc = new @class {
				name = "vector0",
				description = "desc",
				brief_description = "brief_",
				tutorials = [
					new() {
						textContent = "http://",
						title = "test"
					},
					new()
				],
				constructors = [
					new() {
						description = "desc",
						param = [
							new()
						],
						@return = [
							new()
						],
					}
				],
				methods = [
					new() {
						@return = [
						],
						param = [
						],
						return_error = [
						],
						description = "desc",
					},
				],
				members = [],
				signals = [],
				constants = [],
				annotations = [],
				theme_items = [],
				operators = [],
			};

			var d1 = JsonSerializer.Serialize<@class>(doc);
			Debugger.Break();

			var x = new XmlSerializer(doc.GetType());
			x.Serialize(Console.Out, doc);
			TextWriter writer = new StreamWriter(Path.Join(Src.GetThisFilePath(), "testoutput.xml"));
			x.Serialize(writer, doc);
			Debugger.Break();
		}
	}
}
