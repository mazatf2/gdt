using System.Diagnostics;
using System.Text.Json;
using System.Xml.Serialization;

namespace gdt.gresource.forastro.data.res.godot_repos;

public record Link {
	[XmlAttribute("title")] public string? Title;
	[XmlText] public string TextContent = "";
}

public record Tutorials {
	[XmlElement("link")] public Link[] Links;
}

public record ConstructorReturn {
	[XmlAttribute("type")] public string Type;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool? "XmlAttribute/XmlText cannot be used to encode complex types"
	[XmlIgnore] private bool IsBitfieldSpecified;
}

public record ConstructorParam {
	[XmlAttribute("index")] public byte Index;
	[XmlAttribute("name")] public string Name;
	[XmlAttribute("type")] public string Type;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool
	[XmlIgnore] private bool IsBitfieldSpecified;
	[XmlAttribute("default")] public string? Default;
}

public record Constructor {
	[XmlAttribute("name")] public string? Name;
	[XmlAttribute("qualifiers")] public string? Qualifiers;
	[XmlElement("return", Order = 0)] public required ConstructorReturn[] Return; //.xsd order
	[XmlElement("param", Order = 1)] public required ConstructorParam[] Param;
	[XmlElement("description", Order = 2)] public required string Description;
}

public record ConstructorsElement {
	[XmlElement("constructor")] public Constructor[] Constructors;
}

public record MethodReturn {
	[XmlAttribute("type")] public string Type;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool?
	[XmlIgnore] private bool IsBitfieldSpecified;
}

public record MethodReturnError {
	[XmlAttribute("number")] public byte Number;
}

public record MethodParam {
	[XmlAttribute("index")] public byte Index;
	[XmlAttribute("name")] public string Name;
	[XmlAttribute("type")] public string Type;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool?
	[XmlIgnore] private bool IsBitfieldSpecified;
	[XmlAttribute("default")] public string? Default;
}

public record Method {
	[XmlAttribute("name")] public string? Name;
	[XmlAttribute("qualifiers")] public string? Qualifiers;
	[XmlAttribute("is_deprecated")] public bool IsDeprecated; //deprecated bool?
	[XmlIgnore] private bool IsDeprecatedSpecified;
	[XmlAttribute("is_experimental")] public bool IsExperimental; //deprecated bool?
	[XmlIgnore] private bool IsExperimentalSpecified;
	[XmlAttribute("deprecated")] public string? Deprecated;
	[XmlAttribute("experimental")] public string? Experimental;
	[XmlAttribute("keywords")] public string? Keywords;
	[XmlElement("return")] public required MethodReturn[] Return;
	[XmlElement("return_error")] public required MethodReturnError[] ReturnError;
	[XmlElement("param")] public required MethodParam[] Param;
	[XmlElement("description")] public string Description;
}

public record MethodsElement {
	[XmlElement("method")] public Method[] Methods;
}

public record Member {
	[XmlAttribute("name")] public required string Name;
	[XmlAttribute("type")] public required string Type;
	[XmlAttribute("setter")] public required string Setter;
	[XmlAttribute("getter")] public required string Getter;
	[XmlAttribute("overrides")] public string? Overrides;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool?
	[XmlIgnore] private bool IsBitfieldSpecified;
	[XmlAttribute("default")] public string? Default;
	[XmlAttribute("is_deprecated")] public bool IsDeprecated; //deprecated bool?
	[XmlIgnore] private bool IsDeprecatedSpecified;
	[XmlAttribute("is_experimental")] public bool IsExperimental; //deprecated bool?
	[XmlIgnore] private bool IsExperimentalSpecified;
	[XmlAttribute("deprecated")] public string? Deprecated;
	[XmlAttribute("experimental")] public string? Experimental;
	[XmlAttribute("keywords")] public string? Keywords;
	[XmlText] public required string TextContent;
}

public record MembersElement {
	[XmlElement("member")] public Member[] Members;
}

public record SignalParam {
	[XmlAttribute("index")] public byte Index;
	[XmlAttribute("name")] public string Name;
	[XmlAttribute("type")] public string Type;
	[XmlAttribute("keywords")] public string? Keywords;
}

public record Signal {
	[XmlAttribute("name")] public string? Name;
	[XmlAttribute("is_deprecated")] public bool IsDeprecated; //deprecated bool?
	[XmlIgnore] private bool IsDeprecatedSpecified;
	[XmlAttribute("is_experimental")] public bool IsExperimental; //deprecated bool?
	[XmlIgnore] private bool IsExperimentalSpecified;
	[XmlAttribute("deprecated")] public string? Deprecated;
	[XmlAttribute("experimental")] public string? Experimental;
	[XmlElement("param")] public SignalParam[] Param;
	[XmlElement("description")] public required string Description;
}

public record SignalsElement {
	[XmlElement("signal")] public Signal[] Signals;
}

public record Constant {
	[XmlAttribute("name")] public required string Name;
	[XmlAttribute("value")] public required string Value;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool?
	[XmlIgnore] private bool IsBitfieldSpecified;
	[XmlAttribute("is_deprecated")] public bool IsDeprecated; //deprecated bool?
	[XmlIgnore] private bool IsDeprecatedSpecified;
	[XmlAttribute("is_experimental")] public bool IsExperimental; //deprecated bool?
	[XmlIgnore] private bool IsExperimentalSpecified;
	[XmlAttribute("deprecated")] public string? Deprecated;
	[XmlAttribute("experimental")] public string? Experimental;
	[XmlAttribute("keywords")] public string? Keywords;
}

public record ConstantsElement {
	[XmlElement("constant")] public Constant[] Constants;
}

public record AnnotationReturn {
	[XmlAttribute("type")] public required string Type;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool?
	[XmlIgnore] private bool IsBitfieldSpecified;
}

public record AnnotationParam {
	[XmlAttribute("index")] public string Index;
	[XmlAttribute("name")] public string Name;
	[XmlAttribute("type")] public string Type;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool?
	[XmlIgnore] private bool IsBitfieldSpecified;
	[XmlAttribute("default")] public string? Default;
}

public record Annotation {
	[XmlAttribute("name")] public string? Name;
	[XmlAttribute("qualifiers")] public string? Qualifiers;
	[XmlAttribute("keywords")] public string? Keywords;
	[XmlElement("param")] public AnnotationParam[] Param;
	[XmlElement("description")] public string Description;
}

public record AnnotationsElement {
	[XmlElement("annotation")] public Annotation[] Annotations;
}

public record ThemeItem {
	[XmlAttribute("name")] public required string Name;
	[XmlAttribute("data_type")] public required string DataType;
	[XmlAttribute("type")] public required string Type;
	[XmlAttribute("default")] public string? Default;
	[XmlAttribute("deprecated")] public string? Deprecated;
	[XmlAttribute("experimental")] public string? Experimental;
	[XmlAttribute("keywords")] public string? Keywords;
	[XmlText] public required string TextContent;
}

public record ThemeItemsElement {
	[XmlElement("theme_item")] public ThemeItem[] ThemeItems;
}

public record OperatorReturn {
	[XmlAttribute("type")] public required string Type;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool?
	[XmlIgnore] private bool IsBitfieldSpecified;
}

public record OperatorParam {
	[XmlAttribute("index")] public string Index;
	[XmlAttribute("name")] public string Name;
	[XmlAttribute("type")] public string Type;
	[XmlAttribute("enum")] public string? Enum;
	[XmlAttribute("is_bitfield")] public bool IsBitfield; //bool?
	[XmlIgnore] private bool IsBitfieldSpecified;
	[XmlAttribute("default")] public string? Default;
}

public record Operator {
	[XmlAttribute("name")] public string? Name;
	[XmlAttribute("qualifiers")] public string? Qualifiers;
	[XmlElement("return")] public OperatorReturn Return;
	[XmlElement("param")] OperatorParam[] Param;
	[XmlElement("description"),] public required string Description;
}

public record OperatorsElement {
	[XmlElement("operator")] public Operator[] Operators;
}

[XmlRoot("class")]
public record Class {
	[XmlAttribute("name")] public required string Name;
	[XmlAttribute("inherits")] public string? Inherits;
	[XmlAttribute("api_type")] public string? ApiType;
	[XmlAttribute("version")] public float Version; //float? deprecated
	[XmlIgnore] public bool VersionSpecified;
	[XmlAttribute("is_deprecated")] public bool IsDeprecated; //bool? deprecated
	[XmlIgnore] public bool IsDeprecatedSpecified;
	[XmlAttribute("is_experimental")] public bool IsExperimental; //bool? deprecated
	[XmlIgnore] public bool IsExperimentalSpecified;
	[XmlAttribute("deprecated")] public string? Deprecated;
	[XmlAttribute("experimental")] public string? Experimental;
	[XmlAttribute("keywords")] public string? Keywords;

	[XmlElement("brief_description")] public string BriefDescription;
	[XmlElement("description")] public required string Description;

	[XmlElement("tutorials")] public required Tutorials Tutorials;
	[XmlElement("constructors")] public required ConstructorsElement Constructors;
	[XmlElement("methods")] public required MethodsElement Methods;
	[XmlElement("members")] public required MembersElement Members;
	[XmlElement("signals")] public required SignalsElement Signals;
	[XmlElement("constants")] public required ConstantsElement Constants;
	[XmlElement("annotations")] public required AnnotationsElement Annotations;
	[XmlElement("theme_items")] public required ThemeItemsElement ThemeItems;
	[XmlElement("operators")] public required OperatorsElement Operators;

	[XmlAttribute(Namespace = "http://www.w3.org/2001/XMLSchema-instance", AttributeName = "noNamespaceSchemaLocation")]
	public string xsi_noNamespaceSchemaLocation = "DocClass.xsd";

	public static Class Load(string filepath) {
		var serializer = new XmlSerializer(typeof(Class));
		var file = File.OpenRead(filepath);
		var obj = (Class)serializer.Deserialize(file);
		return obj;
	}
}

class Testrun1 {
	public static void testrun1() {
		var doc1 = new Class {
			Name = "1",
			Description = "1",
			BriefDescription = "1",
			Tutorials = new() {
				Links = [
					new() {
						Title = "1",
						TextContent = "1"
					},
					new() { },
				]
			},
			Constructors = new() {
				Constructors = [
					new Constructor {
						Name = "1",
						Qualifiers = "1",
						Return = [
							new() { Type = "1", Enum = "1", IsBitfield = true },
						],
						Param = [
							new() {
								Index = 0,
								Name = "null",
								Type = "null",
								Enum = "null",
								IsBitfield = true,
								Default = "null"
							},
							new() { },
						],
						Description = "1",
					},
				]
			},
			Methods = new() {
				Methods = [
				]
			},
			Members = new() {
				Members = [
				]
			},
			Signals = new() {
				Signals = [
				]
			},
			Constants = new() {
				Constants = [
				]
			},
			Annotations = new() {
				Annotations = [
				]
			},
			ThemeItems = new() {
				ThemeItems = [
				]
			},
			Operators = new() {
				Operators = [
				]
			},
		};

		var d1 = JsonSerializer.Serialize<Class>(doc1);
		Debugger.Break();

		var x = new XmlSerializer(doc1.GetType());
		x.Serialize(Console.Out, doc1);
		TextWriter writer = new StreamWriter(Path.Join(Src.GetThisFilePath(), "testoutput.xml"));
		x.Serialize(writer, doc1);
		Debugger.Break();
	}
}
